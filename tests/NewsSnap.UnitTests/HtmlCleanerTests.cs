using NewsSnap.PipelineWorker;

namespace NewsSnap.UnitTests;

public class HtmlCleanerTests
{
    [Fact]
    public void ToExtract_RemovesScriptAndStyle()
    {
        var html = "<p>Hello news</p><script>alert('x')</script><style>body { color: red; }</style>";

        var extract = HtmlCleaner.ToExtract(html);

        Assert.Contains("Hello news", extract);
        Assert.DoesNotContain("alert", extract);
        Assert.DoesNotContain("color", extract);
    }

    [Fact]
    public void ToExtract_IsNeverLongerThan300Characters()
    {
        var html = "<p>" + new string('a', 1000) + "</p>";

        var extract = HtmlCleaner.ToExtract(html);

        Assert.True(extract.Length <= 300);
    }
}