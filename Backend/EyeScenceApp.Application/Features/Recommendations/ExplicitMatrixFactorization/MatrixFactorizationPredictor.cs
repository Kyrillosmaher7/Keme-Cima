

namespace EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;

public sealed class MatrixFactorizationPredictor
{
    public double Predict(MatrixFactorizationModel model, string userId, Guid digitalContentId)
    {
        if (!model.UserFactors.TryGetValue(userId, out var userVector))
        {
            throw new ArgumentException("Unknown user.");
        }
        if (!model.ItemFactors.TryGetValue(digitalContentId, out var itemVector))
        {
            throw new ArgumentException("Unknown content.");
        }
        double prediction = model.GlobalMean + model.UserBiases[userId] + model.ItemBiases[digitalContentId];
        for (int k = 0; k < model.NumberOfFeatures; k++)
        {
            prediction += userVector[k] * itemVector[k];
        }
        return prediction;
    }
}
