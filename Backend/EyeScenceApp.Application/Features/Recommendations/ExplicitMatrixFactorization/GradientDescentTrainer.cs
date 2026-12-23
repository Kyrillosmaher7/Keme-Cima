

namespace EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;

public sealed class GradientDescentTrainer
{
    private readonly CostFunction _costFunction;

    public GradientDescentTrainer(CostFunction costFunction)
    {
        _costFunction = costFunction;
    }

    public MatrixFactorizationModel Train(IReadOnlyCollection<RatingInteraction> interactions,MatrixFactorizationTrainingOptions options,Action<int, double>? epochCompleted = null)
    {
        ValidateInputs(interactions, options);

        var model = InitializeModel(interactions, options);
        int numberOfFeatures = options.NumberOfFeatures;

        double initialCost = _costFunction.Calculate(model, interactions, options.Regularization);

        epochCompleted?.Invoke(0, initialCost);

        // Stochastic gradient descent: every rating updates its own user and item
        // immediately, so the step size does not shrink as the dataset grows.
        var order = interactions.ToArray();
        var random = new Random(options.RandomSeed);
        double rate = options.LearningRate;
        double lambda = options.Regularization;

        for (int epoch = 1; epoch <= options.Epochs; epoch++)
        {
            random.Shuffle(order);

            foreach (var interaction in order)
            {
                var userVector = model.UserFactors[interaction.UserId];
                var itemVector = model.ItemFactors[interaction.DigitalContentId];
                double userBias = model.UserBiases[interaction.UserId];
                double itemBias = model.ItemBiases[interaction.DigitalContentId];

                double prediction = model.GlobalMean + userBias + itemBias;
                for (int k = 0; k < numberOfFeatures; k++)
                    prediction += userVector[k] * itemVector[k];

                double error = interaction.Rating - prediction;

                model.UserBiases[interaction.UserId] = userBias + rate * (error - lambda * userBias);
                model.ItemBiases[interaction.DigitalContentId] = itemBias + rate * (error - lambda * itemBias);

                for (int k = 0; k < numberOfFeatures; k++)
                {
                    double user = userVector[k];
                    double item = itemVector[k];
                    userVector[k] += rate * (error * item - lambda * user);
                    itemVector[k] += rate * (error * user - lambda * item);
                }
            }

            epochCompleted?.Invoke(epoch, _costFunction.Calculate(model, interactions, lambda));
        }

        return model;
    }

    private static MatrixFactorizationModel InitializeModel(
        IReadOnlyCollection<RatingInteraction> interactions,
        MatrixFactorizationTrainingOptions options)
    {
        var random = new Random(options.RandomSeed);

        var userFactors = new Dictionary<string, double[]>();
        var itemFactors = new Dictionary<Guid, double[]>();

        var userBiases = new Dictionary<string, double>();
        var itemBiases = new Dictionary<Guid, double>();

        foreach (var interaction in interactions)
        {
            if (!userFactors.ContainsKey(interaction.UserId))
            {
                userFactors[interaction.UserId] =
                    CreateRandomVector(options.NumberOfFeatures, random);

                userBiases[interaction.UserId] = 0;
            }

            if (!itemFactors.ContainsKey(interaction.DigitalContentId))
            {
                itemFactors[interaction.DigitalContentId] =
                    CreateRandomVector(options.NumberOfFeatures, random);

                itemBiases[interaction.DigitalContentId] = 0;
            }
        }

        double globalMean =
            interactions.Average(x => x.Rating);

        return new MatrixFactorizationModel
        {
            UserFactors = userFactors,
            ItemFactors = itemFactors,
            UserBiases = userBiases,
            ItemBiases = itemBiases,
            GlobalMean = globalMean,
            NumberOfFeatures = options.NumberOfFeatures
        };
    }

    private static double[] CreateRandomVector(
        int numberOfFeatures,
        Random random)
    {
        var vector = new double[numberOfFeatures];

        for (int i = 0; i < numberOfFeatures; i++)
        {
            vector[i] = (random.NextDouble() - 0.5) * 0.1;
        }

        return vector;
    }

    private static void ValidateInputs(
        IReadOnlyCollection<RatingInteraction> interactions,
        MatrixFactorizationTrainingOptions options)
    {
        ArgumentNullException.ThrowIfNull(interactions);
        ArgumentNullException.ThrowIfNull(options);

        if (interactions.Count == 0)
            throw new ArgumentException("Training data cannot be empty.");

        if (options.NumberOfFeatures <= 0 || options.Epochs <= 0)
            throw new ArgumentOutOfRangeException(
                "Features and epochs must be positive.");

        if (options.LearningRate <= 0 ||
            !double.IsFinite(options.LearningRate))
            throw new ArgumentOutOfRangeException(
                nameof(options.LearningRate));

        if (options.Regularization < 0 ||
            !double.IsFinite(options.Regularization))
            throw new ArgumentOutOfRangeException(
                nameof(options.Regularization));

        foreach (var interaction in interactions)
        {
            if (string.IsNullOrWhiteSpace(interaction.UserId))
                throw new ArgumentException("Invalid user ID.");

            if (interaction.DigitalContentId == Guid.Empty)
                throw new ArgumentException("Invalid content ID.");

            if (!double.IsFinite(interaction.Rating) ||
                interaction.Rating < 0 ||
                interaction.Rating > 5)
                throw new ArgumentException(
                    "Rating must be between 0 and 5.");
        }
    }
}
