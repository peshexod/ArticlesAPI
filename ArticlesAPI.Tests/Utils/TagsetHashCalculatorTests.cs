using ArticlesAPI.Core.Utils;
using FluentAssertions;
using Xunit;

namespace ArticlesAPI.Tests.Utils;

public class TagsetHashCalculatorTests
{
    [Fact]
    public void CalculateHash_WithSameTagIds_ShouldReturnSameHash()
    {
        // Arrange
        var tagIds1 = new List<int> { 1, 2, 3 };
        var tagIds2 = new List<int> { 3, 1, 2 }; // Same IDs, different order

        // Act
        var hash1 = TagsetHashCalculator.CalculateHash(tagIds1);
        var hash2 = TagsetHashCalculator.CalculateHash(tagIds2);

        // Assert
        hash1.Should().Be(hash2);
    }

    [Fact]
    public void CalculateHash_WithDifferentTagIds_ShouldReturnDifferentHash()
    {
        // Arrange
        var tagIds1 = new List<int> { 1, 2, 3 };
        var tagIds2 = new List<int> { 1, 2, 4 };

        // Act
        var hash1 = TagsetHashCalculator.CalculateHash(tagIds1);
        var hash2 = TagsetHashCalculator.CalculateHash(tagIds2);

        // Assert
        hash1.Should().NotBe(hash2);
    }

    [Fact]
    public void CalculateHash_WithEmptyList_ShouldReturnValidHash()
    {
        // Arrange
        var tagIds = new List<int>();

        // Act
        var hash = TagsetHashCalculator.CalculateHash(tagIds);

        // Assert
        hash.Should().NotBeNullOrEmpty();
        hash.Length.Should().Be(64); // SHA-256 hash length
    }

    [Fact]
    public void GenerateSectionTitle_WithNormalLength_ShouldReturnConcatenatedNames()
    {
        // Arrange
        var tagNames = new List<string> { "C#", "ASP.NET", "Entity Framework" };

        // Act
        var title = TagsetHashCalculator.GenerateSectionTitle(tagNames);

        // Assert
        title.Should().Be("ASP.NET, C#, Entity Framework");
    }

    [Fact]
    public void GenerateSectionTitle_WithLongNames_ShouldTruncateToMaxLength()
    {
        // Arrange
        var longName = new string('A', 400);
        var tagNames = new List<string> { longName, longName, longName };

        // Act
        var title = TagsetHashCalculator.GenerateSectionTitle(tagNames, 1024);

        // Assert
        Assert.True(title.Length <= 1024);
        title.Should().EndWith("...");
    }

    [Fact]
    public void GenerateSectionTitle_ShouldSortTagsAlphabetically()
    {
        // Arrange
        var tagNames = new List<string> { "Zebra", "Alpha", "Beta" };

        // Act
        var title = TagsetHashCalculator.GenerateSectionTitle(tagNames);

        // Assert
        title.Should().Be("Alpha, Beta, Zebra");
    }
}
