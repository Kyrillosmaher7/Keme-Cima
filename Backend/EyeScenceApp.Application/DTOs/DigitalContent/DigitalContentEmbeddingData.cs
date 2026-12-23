
namespace EyeScenceApp.Application.DTOs.DigitalContent
{
    public sealed class DigitalContentEmbeddingData
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string ShortDescription { get; set; } = string.Empty;

        public string CountryOfOrigin { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public int? DurationByMinutes { get; set; }

        public string ContentType { get; set; } = string.Empty;

        public List<string> Genres { get; set; } = new();

        public List<DigitalContentContributorData> Contributors { get; set; } = new();
    }

    public sealed class DigitalContentContributorData
    {
        public string Name { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public int? DisplayOrder { get; set; } = 0;
    }

    public sealed record DigitalContentIndexBatchResult(int IndexedCount, Guid? LastProcessedId);

}