using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

/// <summary>
/// Updates item latent factors while user factors remain fixed.
/// </summary>
public sealed class ItemFactorUpdater
{
    private readonly LinearSystemSolver _solver;

    public ItemFactorUpdater(LinearSystemSolver solver)
    {
        _solver = solver ?? throw new ArgumentNullException(nameof(solver));
    }

    public void Update(
        ImplicitMatrixFactorizationModel model,
        ImplicitInteractionDataset dataset,
        double[,] userGramMatrix,
        double regularization)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(dataset);
        ArgumentNullException.ThrowIfNull(userGramMatrix);

        ValidateInputs(model, userGramMatrix, regularization);

        var numberOfFeatures = model.NumberOfFeatures;

        var interactionsByItem = dataset.Preferences
            .GroupBy(x => x.DigitalContentId);

        foreach (var itemGroup in interactionsByItem)
        {
            var matrix = (double[,])userGramMatrix.Clone();
            var rightHandSide = new double[numberOfFeatures];

            AddRegularization(matrix, regularization);

            foreach (var interaction in itemGroup)
            {
                if (!model.UserFactors.TryGetValue(
                        interaction.UserId,
                        out var userFactors))
                {
                    throw new InvalidOperationException(
                        $"User factors not found for user '{interaction.UserId}'.");
                }

                ValidatePreference(interaction);

                var correction = interaction.Confidence - 1.0;

                for (var row = 0; row < numberOfFeatures; row++)
                {
                    rightHandSide[row] +=
                        interaction.Confidence *
                        interaction.Preference *
                        userFactors[row];

                    for (var column = 0; column < numberOfFeatures; column++)
                    {
                        matrix[row, column] +=
                            correction *
                            userFactors[row] *
                            userFactors[column];
                    }
                }
            }

            var itemFactors = _solver.Solve(matrix, rightHandSide);

            model.SetItemFactor(itemGroup.Key, itemFactors);
        }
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