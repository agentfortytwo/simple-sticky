using SimpleSticky.Core;
using Xunit;

namespace SimpleSticky.Core.Tests;

public class LinkDetectorTests
{
    [Fact]
    public void FindsHttpsLink()
    {
        var links = LinkDetector.FindAll("Siehe https://example.com/path bitte");
        var link = Assert.Single(links);
        Assert.Equal("https://example.com/path", link.Url);
    }

    [Fact]
    public void FindsWwwLinkAndNormalizesIt()
    {
        var link = Assert.Single(LinkDetector.FindAll("www.example.com"));
        Assert.Equal("https://www.example.com", link.Url);
    }

    [Fact]
    public void TrimsTrailingSentencePunctuation()
    {
        var link = Assert.Single(LinkDetector.FindAll("Geh auf https://example.com."));
        Assert.Equal("https://example.com", link.Url);
    }

    [Fact]
    public void KeepsBalancedParentheses()
    {
        var link = Assert.Single(
            LinkDetector.FindAll("(https://en.wikipedia.org/wiki/Sticky_(note))"));
        Assert.Equal("https://en.wikipedia.org/wiki/Sticky_(note)", link.Url);
    }

    [Fact]
    public void DistinctRemovesDuplicates()
    {
        var links = LinkDetector.FindDistinct(
            "https://example.com und nochmal https://example.com");
        Assert.Single(links);
    }

    [Fact]
    public void FindAtReturnsLinkUnderCaret()
    {
        const string text = "Link: https://example.com Ende";
        var link = LinkDetector.FindAt(text, text.IndexOf("example", StringComparison.Ordinal));
        Assert.NotNull(link);
        Assert.Equal("https://example.com", link!.Url);
        Assert.Null(LinkDetector.FindAt(text, 0));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("kein Link hier")]
    public void NoLinksInPlainText(string text) =>
        Assert.Empty(LinkDetector.FindAll(text));
}
