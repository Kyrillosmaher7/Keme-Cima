namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

/// <summary>
/// Trains an implicit-feedback matrix factorization model using ALS.
/// </summary>
public sealed class ImplicitMatrixFactorizationTrainer
{
    private readonly ImplicitFeedbackOptions _options;
    private readonly FactorInitializer _factorInitializer;
    private readonly GramMatrixCalculator _gramMatrixCalculator;
    private readonly UserFactorUpdater _userFactorUpdater;
    private readonly ItemFactorUpdater _itemFactorUpdater;

    public ImplicitMatrixFactorizationTrainer(
        ImplicitFeedbackOptions options,
        FactorInitializer factorInitializer,
        GramMatrixCalculator gramMatrixCalculator,
        UserFactorUpdater userFactorUpdater,
        ItemFactorUpdater itemFactorUpdater)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _factorInitializer = factorInitializer
            ?? throw new ArgumentNullException(nameof(factorInitializer));
        _gramMatrixCalculator = gramMatrixCalculator
            ?? throw new ArgumentNullException(nameof(gramMatrixCalculator));
        _userFactorUpdater = userFactorUpdater
            ?? throw new ArgumentNullException(nameof(userFactorUpdater));
        _itemFactorUpdater = itemFactorUpdater
            ?? throw new ArgumentNullException(nameof(itemFactorUpdater));

        ValidateOptions();
    }

    /// <summary>
    /// Trains and returns an implicit-feedback recommendation model.
    /// </summary>
    public ImplicitMatrixFactorizationModel Train(
        ImplicitInteractionDataset dataset)
    {
        ArgumentNullException.ThrowIfNull(dataset);

        if (dataset.Preferences.Count == 0)
        {
            throw new ArgumentException(
                "Training dataset must contain at least one interaction.",
                nameof(dataset));
        }

        var model = new ImplicitMatrixFactorizationModel(
            _options.NumberOfFeatures);

        _factorInitializer.InitializeItemFactors(
            model,
            dataset.DigitalContentIds,
            _options.RandomSeed);

        for (var iteration = 0;
             iteration < _options.NumberOfIterations;
             iteration++)
        {
            // Step 1: Calculate X^T * X using the current item factors.
            var itemGramMatrix = _gramMatrixCalculator.Calculate(
                model.ItemFactors.Values,
                model.NumberOfFeatures);

            // Step 2: Update all user factors while item factors are fixed.
            _userFactorUpdater.Update(
                model,
                dataset,
                itemGramMatrix,
                _options.Regularization);

            // Step 3: Calculate W^T * W using the updated user factors.
            var userGramMatrix = _gramMatrixCalculator.Calculate(
                model.UserFactors.Values,
                model.NumberOfFeatures);

            // Step 4: Update all item factors while user factors are fixed.
            _itemFactorUpdater.Update(
                model,
                dataset,
                userGramMatrix,
                _options.Regularization);
        }

        return model;
    }

    private void ValidateOptions()
    {
        if (_options.NumberOfFeatures <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(_options.NumberOfFeatures));
        }

        if (_options.NumberOfIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(_options.NumberOfIterations));
        }

        if (!double.IsFinite(_options.Regularization) ||
            _options.Regularization <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(_options.Regularization),
                "Regularization must be positive and finite.");
        }
    }
}