
namespace EyeScenceApp.Domain.Entities
{
    public class DigitalContentIndexingCheckpoint
    {
        public int Id { get; set; }

        /// <summary>
        /// Last content ID successfully uploaded to Qdrant.
        /// Null means indexing has not processed any content yet.
        /// </summary>
        public Guid? LastProcessedId { get; set; }

        /// <summary>
        /// Total number of content records successfully indexed.
        /// </summary>
        public int TotalIndexed { get; set; }

        /// <summary>
        /// Current indexing status.
        /// </summary>
        public IndexingStatus Status { get; set; } = IndexingStatus.NotStarted;

        public DateTime? StartedAt { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Stores the most recent indexing error, if any.
        /// </summary>
        public string? LastError { get; set; }
    }

    public enum IndexingStatus
    {
        NotStarted = 0,
        Running = 1,
        Completed = 2,
        Failed = 3
    }
}
