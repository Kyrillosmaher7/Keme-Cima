
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Infrastructure.VectorDb.Indexing;

namespace EyeScenceApp.Infrastructure.Tests.VectorDb.Indexing;

public class DigitalContentEmbeddingTextBuilderTests
{
    private readonly DigitalContentEmbeddingTextBuilder _builder = new();

    [Fact]
    public void Build_ShouldIncludeContentInformation()
    {
        var content = new DigitalContentEmbeddingData
        {
            Id = Guid.NewGuid(),
            Title = "Interstellar",
            ShortDescription = "A science fiction film about space exploration.",
            CountryOfOrigin = "United States",
            ReleaseYear = 2014,
            DurationByMinutes = 169,
            ContentType = "Movie",
            Genres = new List<string>
            {
                "Science Fiction",
                "Adventure"
            }
        };

        var result = _builder.Build(content);

        Assert.Contains("Title: Interstellar", result);
        Assert.Contains("Overview: A science fiction film", result);
        Assert.Contains("Content Type: Movie", result);
        Assert.Contains("Genres: Science Fiction, Adventure", result);
        Assert.Contains("Country: United States", result);
        Assert.Contains("Release Year: 2014", result);
        Assert.Contains("Duration: 169 minutes", result);
    }

    [Fact]
    public void Build_ShouldPreserveArabicGenreNames()
    {
        var content = new DigitalContentEmbeddingData
        {
            Title = "فيلم تجريبي",
            ShortDescription = "وصف الفيلم",
            Genres = new List<string>
            {
                "خيال علمي",
                "مغامرات"
            }
        };

        var result = _builder.Build(content);

        Assert.Contains("خيال علمي", result);
        Assert.Contains("مغامرات", result);
    }

    [Fact]
    public void Build_ShouldRemoveDuplicateGenres()
    {
        var content = new DigitalContentEmbeddingData
        {
            Title = "Test Movie",
            ShortDescription = "Test description",
            Genres = new List<string>
            {
                "Drama",
                "Drama",
                " drama "
            }
        };

        var result = _builder.Build(content);

        Assert.Contains("Genres: Drama", result);
        Assert.DoesNotContain("Drama, Drama", result);
    }

    [Fact]
    public void Build_ShouldOmitOptionalFieldsWhenMissing()
    {
        var content = new DigitalContentEmbeddingData
        {
            Title = "Test Movie",
            ShortDescription = "Test description"
        };

        var result = _builder.Build(content);

        Assert.DoesNotContain("Duration:", result);
        Assert.DoesNotContain("Genres:", result);
        Assert.DoesNotContain("Country:", result);
        Assert.DoesNotContain("Release Year:", result);
        Assert.DoesNotContain("Cast and Crew:", result);
    }

    [Fact]
    public void Build_ShouldIncludeContributorsWithTheirRoles()
    {
        var content = new DigitalContentEmbeddingData
        {
            Title = "Interstellar",
            ShortDescription = "A science fiction film.",
            Contributors = new List<DigitalContentContributorData>
            {
                new()
                {
                    Name = "Christopher Nolan",
                    Role = "Director",
                    Department = "Directing",
                    DisplayOrder = 0
                },
                new()
                {
                    Name = "Matthew McConaughey",
                    Role = "Actor",
                    Department = "Acting",
                    DisplayOrder = 1
                }
            }
        };

        var result = _builder.Build(content);

        Assert.Contains("Cast and Crew:", result);
        Assert.Contains("Christopher Nolan (Director) - Directing", result);
        Assert.Contains("Matthew McConaughey (Actor) - Acting", result);
    }

    [Fact]
    public void Build_ShouldOrderContributorsByDisplayOrder()
    {
        var content = new DigitalContentEmbeddingData
        {
            Title = "Test Movie",
            ShortDescription = "Test description",
            Contributors = new List<DigitalContentContributorData>
            {
                new()
                {
                    Name = "Actor Two",
                    Role = "Actor",
                    DisplayOrder = 2
                },
                new()
                {
                    Name = "Director",
                    Role = "Director",
                    DisplayOrder = 0
                },
                new()
                {
                    Name = "Actor One",
                    Role = "Actor",
                    DisplayOrder = 1
                }
            }
        };

        var result = _builder.Build(content);

        var directorIndex = result.IndexOf("Director (Director)");
        var actorOneIndex = result.IndexOf("Actor One (Actor)");
        var actorTwoIndex = result.IndexOf("Actor Two (Actor)");

        Assert.True(directorIndex < actorOneIndex);
        Assert.True(actorOneIndex < actorTwoIndex);
    }

    [Fact]
    public void Build_ShouldOmitEmptyContributorNames()
    {
        var content = new DigitalContentEmbeddingData
        {
            Title = "Test Movie",
            ShortDescription = "Test description",
            Contributors = new List<DigitalContentContributorData>
            {
                new()
                {
                    Name = " ",
                    Role = "Actor"
                },
                new()
                {
                    Name = "Christopher Nolan",
                    Role = "Director"
                }
            }
        };

        var result = _builder.Build(content);

        Assert.Contains("Christopher Nolan (Director)", result);
        Assert.DoesNotContain("Cast and Crew:  (Actor)", result);
    }

    [Fact]
    public void Build_ShouldRemoveDuplicateContributors()
    {
        var content = new DigitalContentEmbeddingData
        {
            Title = "Test Movie",
            ShortDescription = "Test description",
            Contributors = new List<DigitalContentContributorData>
            {
                new()
                {
                    Name = "Christopher Nolan",
                    Role = "Director",
                    Department = "Directing"
                },
                new()
                {
                    Name = "Christopher Nolan",
                    Role = "Director",
                    Department = "Directing"
                }
            }
        };

        var result = _builder.Build(content);

        Assert.Equal(
            1,
            CountOccurrences(result, "Christopher Nolan (Director) - Directing"));
    }

    private static int CountOccurrences(string text, string value)
    {
        return text.Split(value).Length - 1;
    }
}
