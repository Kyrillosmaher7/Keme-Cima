

namespace EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;

public sealed class CostFunction
{
    public double Calculate(MatrixFactorizationModel model, IReadOnlyCollection<RatingInteraction> interactions, double regularization)
    {
        if (interactions.Count == 0)
            throw new ArgumentException("Interactions cannot be empty.");

        double squaredError = 0;

        foreach (var interaction in interactions)
        {
            double prediction = model.GlobalMean + model.UserBiases[interaction.UserId] + model.ItemBiases[interaction.DigitalContentId];

            var userVector = model.UserFactors[interaction.UserId];

            var itemVector = model.ItemFactors[interaction.DigitalContentId];

            for (int k = 0; k < model.NumberOfFeatures; k++)
            {
                prediction += userVector[k] * itemVector[k];
            }

            double error = prediction - interaction.Rating;

            squaredError += error * error;
        }

        double cost = squaredError / (2.0 * interactions.Count);

        // Penalise each user and item once per rating that involves it, which is
        // the objective the stochastic trainer optimises.
        foreach (var interaction in interactions)
        {
            double userBias = model.UserBiases[interaction.UserId];
            double itemBias = model.ItemBiases[interaction.DigitalContentId];
            double penalty = userBias * userBias + itemBias * itemBias;

            foreach (double value in model.UserFactors[interaction.UserId])
                penalty += value * value;

            foreach (double value in model.ItemFactors[interaction.DigitalContentId])
                penalty += value * value;

            cost += regularization * penalty / (2.0 * interactions.Count);
        }

        return cost;
    }
}
