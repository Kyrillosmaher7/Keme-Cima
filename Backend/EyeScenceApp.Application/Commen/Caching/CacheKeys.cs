namespace EyeScenceApp.Application.Common.Caching;

public static class CacheKeys
{
    public static class DigitalContent
    {
        public const string All = "digital-content:all";

        public static string Paginated(int pageNumber, int pageSize) => $"{All}:page:{pageNumber}:size:{pageSize}";

        public static string ById(Guid id) => $"digital-content:{id}";

        public static string Similar(Guid id) => $"digital-content:similar:{id}";

        public static string ByGenre(int genreId, int pageNumber, int pageSize) => $"digital-content:genre:{genreId}:page:{pageNumber}:size:{pageSize}";
    }

    public static class Genres
    {
        public const string All = "genres:all";

        public static string ById(int id) => $"genres:{id}";
    }

    public static class Celebrities
    {
        public const string All = "celebrities:all";

        public static string ById(Guid id) => $"celebrities:{id}";
    }
}