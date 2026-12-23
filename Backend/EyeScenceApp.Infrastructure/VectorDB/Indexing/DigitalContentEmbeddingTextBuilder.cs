


using EyeScenceApp.Application.DTOs.DigitalContent;

namespace EyeScenceApp.Infrastructure.VectorDb.Indexing;

public sealed class DigitalContentEmbeddingTextBuilder
{
    public string Build(DigitalContentEmbeddingData content)
    {
        ArgumentNullException.ThrowIfNull(content);

        var sections = new List<string>();

        AddSection(sections, "Title", content.Title);
        AddSection(sections, "Overview", content.ShortDescription);
        AddSection(sections, "Content Type", content.ContentType);

        AddSection(
            sections,
            "Genres",
            string.Join(", ", content.Genres
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)));

        AddSection(sections, "Country", content.CountryOfOrigin);

        if (content.ReleaseYear > 0)
            AddSection(sections, "Release Year", content.ReleaseYear.ToString());

        if (content.DurationByMinutes.HasValue)
            AddSection(
                sections,
                "Duration",
                $"{content.DurationByMinutes.Value} minutes");

        var contributors = content.Contributors
            .Where(x => !string.IsNullOrWhiteSpace(x.Name))
            .OrderBy(x => x.DisplayOrder)
            .Select(x =>
            {
                var description = x.Name.Trim();

                if (!string.IsNullOrWhiteSpace(x.Role))
                    description += $" ({x.Role.Trim()})";

                if (!string.IsNullOrWhiteSpace(x.Department))
                    description += $" - {x.Department.Trim()}";

                return description;
            })
            .Distinct(StringComparer.OrdinalIgnoreCase);

        AddSection(
            sections,
            "Cast and Crew",
            string.Join(", ", contributors));

        return string.Join(". ", sections) + ".";
    }

    private static void AddSection(
        ICollection<string> sections,
        string label,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        sections.Add($"{label}: {value.Trim()}");
    }
}
