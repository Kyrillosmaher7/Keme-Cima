using EyeScenceApp.Domain.Shared;
using Microsoft.Extensions.Options;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Numerics;

namespace EyeScenceApp.Infrastructure.VectorDb.Embeddings;

public sealed class OnnxEmbeddingModel : IDisposable
{
    private readonly InferenceSession _session;
    private readonly SemaphoreSlim _inferenceSemaphore;
    private readonly int _vectorSize;
    private readonly int _maxBatchSize;

    private readonly string _inputIdsName;
    private readonly string _attentionMaskName;
    private readonly string _outputName;

    public OnnxEmbeddingModel(IOptions<EmbeddingModelOptions> options)
    {
        var settings = options.Value;

        if (!File.Exists(settings.ModelPath))
        {
            throw new FileNotFoundException( "E5 ONNX model was not found.",settings.ModelPath);
        }

        _vectorSize = settings.VectorSize;
        _maxBatchSize = settings.MaxBatchSize;

        if (_vectorSize != 768)
        {
            throw new InvalidOperationException( "multilingual-e5-base requires a 768-dimensional vector.");
        }

        if (_maxBatchSize < 1)
        {
            throw new InvalidOperationException( "MaxBatchSize must be greater than zero.");
        }

        var sessionOptions = new SessionOptions
        {
            ExecutionMode = ExecutionMode.ORT_SEQUENTIAL,
            GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL,
            IntraOpNumThreads = settings.IntraOpNumThreads,
            InterOpNumThreads = 1
        };

        _session = new InferenceSession( settings.ModelPath,sessionOptions);

        _inferenceSemaphore = new SemaphoreSlim( settings.MaxConcurrentInferences,settings.MaxConcurrentInferences);

        // Inspect the model rather than assuming its input names.
        _inputIdsName = FindInputName("input_ids");
        _attentionMaskName = FindInputName("attention_mask");

        _outputName = _session.OutputMetadata.Keys
                                            .FirstOrDefault(name =>
                                                name.Contains("last_hidden_state",
                                                    StringComparison.OrdinalIgnoreCase))
                                            ?? _session.OutputMetadata.Keys.First();

        ValidateInputTypes();
    }

    public async Task<IReadOnlyList<float[]>> GenerateAsync( IReadOnlyList<int[]> tokenizedTexts,CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tokenizedTexts);

        if (tokenizedTexts.Count == 0)
            return Array.Empty<float[]>();

        var results = new List<float[]>(tokenizedTexts.Count);

        for (var offset = 0; offset < tokenizedTexts.Count; offset += _maxBatchSize)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var batch = tokenizedTexts
                .Skip(offset)
                .Take(_maxBatchSize)
                .ToArray();

            await _inferenceSemaphore.WaitAsync(cancellationToken);

            try
            {
                // ONNX Runtime's Run API is synchronous. Run it on a
                // worker thread so the ASP.NET request thread is not blocked.
                var batchResults = await Task.Run(
                    () => RunBatch(batch),
                    cancellationToken);

                results.AddRange(batchResults);
            }
            finally
            {
                _inferenceSemaphore.Release();
            }
        }

        return results;
    }

    private IReadOnlyList<float[]> RunBatch(int[][] sequences)
    {
        var batchSize = sequences.Length;
        var sequenceLength = sequences.Max(x => x.Length);

        var inputIds = new long[batchSize * sequenceLength];
        var attentionMask = new long[batchSize * sequenceLength];

        for (var batchIndex = 0; batchIndex < batchSize; batchIndex++)
        {
            var sequence = sequences[batchIndex];

            for (var tokenIndex = 0; tokenIndex < sequence.Length; tokenIndex++)
            {
                var index = batchIndex * sequenceLength + tokenIndex;

                inputIds[index] = sequence[tokenIndex];
                attentionMask[index] = 1;
            }

            // Remaining positions are already:
            // inputIds = 0, attentionMask = 0.
            //
            // XLM-R padding ID is 1, so explicitly set it.
            for (var tokenIndex = sequence.Length;
                 tokenIndex < sequenceLength;
                 tokenIndex++)
            {
                var index = batchIndex * sequenceLength + tokenIndex;
                inputIds[index] = 1;
            }
        }

        var idsTensor = new DenseTensor<long>(
            inputIds,
            new[] { batchSize, sequenceLength });

        var maskTensor = new DenseTensor<long>(
            attentionMask,
            new[] { batchSize, sequenceLength });

        var inputs = new List<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor(
                _inputIdsName,
                idsTensor),

            NamedOnnxValue.CreateFromTensor(
                _attentionMaskName,
                maskTensor)
        };

        using var outputs = _session.Run(inputs);

        var hiddenStates = outputs
            .First(x => x.Name == _outputName)
            .AsTensor<float>();

        var dimensions = hiddenStates.Dimensions;

        if (dimensions.Length != 3)
        {
            throw new InvalidOperationException("Expected ONNX output shape [batch, sequence, hidden].");
        }

        if (dimensions[0] != batchSize ||dimensions[2] != _vectorSize)
        {
            throw new InvalidOperationException($"Unexpected model output shape: [{string.Join(", ", dimensions.ToArray())}].");
        }
        return MeanPoolAndNormalize(
            hiddenStates.ToArray(),
            attentionMask,
            batchSize,
            sequenceLength);
    }

    private IReadOnlyList<float[]> MeanPoolAndNormalize(
     float[] hiddenStates,
     long[] attentionMask,
     int batchSize,
     int sequenceLength)
    {
        var embeddings = new List<float[]>(batchSize);

        for (var batchIndex = 0; batchIndex < batchSize; batchIndex++)
        {
            var embedding = new float[_vectorSize];
            var validTokenCount = 0;

            for (var tokenIndex = 0; tokenIndex < sequenceLength; tokenIndex++)
            {
                var maskIndex = batchIndex * sequenceLength + tokenIndex;

                if (attentionMask[maskIndex] == 0)
                    continue;

                validTokenCount++;

                var hiddenOffset =
                    (batchIndex * sequenceLength + tokenIndex) * _vectorSize;

                for (var dimension = 0; dimension < _vectorSize; dimension++)
                {
                    embedding[dimension] +=
                        hiddenStates[hiddenOffset + dimension];
                }
            }

            if (validTokenCount == 0)
                throw new InvalidOperationException("Empty token sequence.");

            for (var dimension = 0; dimension < _vectorSize; dimension++)
                embedding[dimension] /= validTokenCount;

            var squaredNorm = 0f;

            for (var dimension = 0; dimension < _vectorSize; dimension++)
                squaredNorm += embedding[dimension] * embedding[dimension];

            var norm = MathF.Sqrt(squaredNorm);

            if (norm <= 1e-12f || !float.IsFinite(norm))
                throw new InvalidOperationException("Invalid embedding norm.");

            for (var dimension = 0; dimension < _vectorSize; dimension++)
                embedding[dimension] /= norm;

            embeddings.Add(embedding);
        }

        return embeddings;
    }

    private string FindInputName(string expectedName)
    {
        var name = _session.InputMetadata.Keys.FirstOrDefault(
            key => string.Equals(
                key,
                expectedName,
                StringComparison.OrdinalIgnoreCase));

        return name ?? throw new InvalidOperationException(
            $"ONNX model does not contain the required input '{expectedName}'. " +
            $"Actual inputs: {string.Join(", ", _session.InputMetadata.Keys)}");
    }

    private void ValidateInputTypes()
    {
        var idsType = _session.InputMetadata[_inputIdsName].ElementType;
        var maskType = _session.InputMetadata[_attentionMaskName].ElementType;

        if (idsType != typeof(long) || maskType != typeof(long))
        {
            throw new InvalidOperationException(
                "This implementation expects int64 input_ids and attention_mask. " +
                $"Actual types: input_ids={idsType.Name}, " +
                $"attention_mask={maskType.Name}.");
        }
    }

    public void Dispose()
    {
        _session.Dispose();
        _inferenceSemaphore.Dispose();
    }
}