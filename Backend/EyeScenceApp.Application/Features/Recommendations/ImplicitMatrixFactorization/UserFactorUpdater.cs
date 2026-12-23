using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

/// <summary>
/// Updates user latent factors while item factors remain fixed.
/// </summary>
public sealed class UserFactorUpdater
{
    private readonly LinearSystemSolver _solver;

    public UserFactorUpdater(LinearSystemSolver solver)
    {
        _solver = solver ?? throw new ArgumentNullException(nameof(solver));
    }

    public void Update(
        ImplicitMatrixFactorizationModel model,
        ImplicitInteractionDataset dataset,
        double[,] itemGramMatrix,
        double regularization)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(dataset);
        ArgumentNullException.ThrowIfNull(itemGramMatrix);

        ValidateInputs(model, itemGramMatrix, regularization);

        var numberOfFeatures = model.NumberOfFeatures;

        var interactionsByUser = dataset.Preferences
            .GroupBy(x => x.UserId);

        foreach (var userGroup in interactionsByUser)
        {
            var userFactors = Solve(model, userGroup, itemGramMatrix, regularization);

            model.SetUserFactor(userGroup.Key, userFactors);
        }
    }

    /// <summary>
    /// Solves one user's factor vector against fixed item factors without
    /// modifying the model, so it is safe on a model shared between requests.
    /// </summary>
    public double[] Solve(
        ImplicitMatrixFactorizationModel model,
        IEnumerable<ImplicitUserItemPreference> preferences,
        double[,] itemGramMatrix,
        double regularization)
    {
        var numberOfFeatures = model.NumberOfFeatures;
        var matrix = (double[,])itemGramMatrix.Clone();
        var rightHandSide = new double[numberOfFeatures];

        AddRegularization(matrix, regularization);

        foreach (var interaction in preferences)
        {
            if (!model.ItemFactors.TryGetValue(
                    interaction.DigitalContentId,
                    out var itemFactors))
            {
                throw new InvalidOperationException(
                    $"Item factors not found for content '{interaction.DigitalContentId}'.");
            }

            ValidatePreference(interaction);

            var correction = interaction.Confidence - 1.0;

            for (var row = 0; row < numberOfFeatures; row++)
            {
                rightHandSide[row] +=
                    interaction.Confidence *
                    interaction.Preference *
                    itemFactors[row];

                for (var column = 0; column < numberOfFeatures; column++)
                {
                    matrix[row, column] +=
                        correction *
                        itemFactors[row] *
                        itemFactors[column];
                }
            }
        }

        return _solver.Solve(matrix, rightHandSide);
    }

    private static void AddRegularization(
        double[,] matrix,
        double regularization)
    {
        for (var feature = 0; feature < matrix.GetLength(0); feature++)
        {
            matrix[feature, feature] += regularization;
        }
    }

    private static void ValidateInputs(
        ImplicitMatrixFactorizationModel model,
        double[,] gramMatrix,
        double regularization)
    {
        if (gramMatrix.GetLength(0) != model.NumberOfFeatures ||
            gramMatrix.GetLength(1) != model.NumberOfFeatures)
        {
            throw new ArgumentException(
                "Gram matrix dimensions must match the model feature count.",
                nameof(gramMatrix));
        }

        if (!double.IsFinite(regularization) || regularization <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(regularization),
                "Regularization must be positive and finite.");
        }
    }

    private static void ValidatePreference(ImplicitUserItemPreference preference)
    {
        if (string.IsNullOrWhiteSpace(preference.UserId))
            throw new ArgumentException("User ID cannot be empty.");

        if (preference.DigitalContentId == Guid.Empty)
            throw new ArgumentException("Content ID cannot be empty.");

        if (!double.IsFinite(preference.Preference) ||
            !double.IsFinite(preference.Confidence) ||
            preference.Confidence < 1)
        {
            throw new ArgumentException(
                "Preference must be finite and confidence must be finite and at least 1.");
        }
    }
}