namespace EyeScenceApp.Application.DTOs.DigitalContent
{
    public sealed record DigitalContentSimilarityMatch(
        Guid DigitalContentId,
        float Score
    );
}