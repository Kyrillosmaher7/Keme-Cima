namespace EyeScenceApp.Domain.Shared
{
    public sealed class EmbeddingModelOptions
    {
        public const string SectionName = "EmbeddingModel";

        public string ModelPath { get; set; } = string.Empty;

        public string TokenizerPath { get; set; } = string.Empty;

        public int VectorSize { get; set; } = 768;

        // Includes BOS and EOS special tokens.
        public int MaxSequenceLength { get; set; } = 512;

        public int IntraOpNumThreads { get; set; } = 2;

        // Limits simultaneous inference work on your CPU.
        public int MaxConcurrentInferences { get; set; } = 1;

        // Maximum number of texts processed in one ONNX batch.
        public int MaxBatchSize { get; set; } = 8;
    }
}