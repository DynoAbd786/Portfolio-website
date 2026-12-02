using System.Text.Json;
using AngleSharp.Dom;
using Microsoft.Extensions.DependencyInjection;
using website.Data;

namespace website.tests;

// What search engines and link previews (LinkedIn, Slack, WhatsApp) read from each page's <head>
public class HeadTests : IClassFixture<SiteFactory>
{
    private readonly SiteFactory _factory;
    private readonly HttpClient _client;

    public HeadTests(SiteFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private static string? Meta(IDocument doc, string selector) =>
        doc.QuerySelector(selector)?.GetAttribute("content");

    private async Task<List<Project>> ProjectsAsync()
    {
        using var scope = _factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ProjectService>().GetProjectsAsync();
    }

    [Fact]
    public async Task Project_page_is_described_by_its_result()
    {
        var project = (await ProjectsAsync()).Single(p => p.ProjectUrl == "/projects/hireforge");
        Assert.NotEmpty(project.Result);

        var doc = await Html.GetAsync(_client, "/projects/hireforge");

        Assert.Equal(project.Result, Meta(doc, "meta[name=description]"));
        Assert.Equal(project.Result, Meta(doc, "meta[property='og:description']"));
        Assert.Equal(project.Result, Meta(doc, "meta[name='twitter:description']"));
    }

    [Fact]
    public async Task Every_page_has_a_description_of_its_own()
    {
        var paths = new[] { "/", "/about", "/projects", "/ai-integration" }
            .Concat((await ProjectsAsync()).Select(p => p.ProjectUrl)).ToList();

        var descriptions = new Dictionary<string, string>();
        foreach (var path in paths)
        {
            var description = Meta(await Html.GetAsync(_client, path), "meta[name=description]");
            Assert.False(string.IsNullOrWhiteSpace(description), $"{path} has no description");
            Assert.False(descriptions.TryGetValue(description!, out var other),
                $"{path} has the same description as {other}");
            descriptions[description!] = path;
        }
    }

    [Theory]
    [InlineData("/", "https://mkkai.dev/")]
    [InlineData("/about", "https://mkkai.dev/about")]
    [InlineData("/projects?field=ai-ml", "https://mkkai.dev/projects")]
    [InlineData("/projects/hireforge", "https://mkkai.dev/projects/hireforge")]
    public async Task Shared_link_points_at_the_page_itself(string path, string expected)
    {
        var doc = await Html.GetAsync(_client, path);

        Assert.Equal(expected, Meta(doc, "meta[property='og:url']"));
    }

    [Theory]
    [InlineData("/", "Muhammad Kashif-Khan · Software Engineer")]
    [InlineData("/about", "About · Muhammad Kashif-Khan")]
    [InlineData("/projects", "Work · Muhammad Kashif-Khan")]
    [InlineData("/ai-integration", "AI on this site · Muhammad Kashif-Khan")]
    [InlineData("/projects/hireforge", "HireForge: AI-Run Coding Assessments · Muhammad Kashif-Khan")]
    public async Task Shared_link_is_titled_after_the_page(string path, string expected)
    {
        var doc = await Html.GetAsync(_client, path);

        Assert.Equal(expected, Meta(doc, "meta[property='og:title']"));
        Assert.Equal(expected, Meta(doc, "meta[name='twitter:title']"));
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/projects/hireforge")]
    public async Task Shared_link_shows_a_large_picture_that_exists(string path)
    {
        var doc = await Html.GetAsync(_client, path);

        var image = Meta(doc, "meta[property='og:image']");
        Assert.NotNull(image);
        Assert.StartsWith("https://mkkai.dev/", image);
        Assert.Equal(image, Meta(doc, "meta[name='twitter:image']"));
        Assert.Equal("summary_large_image", Meta(doc, "meta[name='twitter:card']"));
        Assert.Equal("1200", Meta(doc, "meta[property='og:image:width']"));
        Assert.Equal("630", Meta(doc, "meta[property='og:image:height']"));
        Assert.False(string.IsNullOrWhiteSpace(Meta(doc, "meta[property='og:image:alt']")));

        var file = await _client.GetAsync(new Uri(image!).AbsolutePath);
        Assert.True(file.IsSuccessStatusCode, $"{image} returned {(int)file.StatusCode}");
        Assert.Equal("image/jpeg", file.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Homepage_tells_search_engines_who_the_site_is_about()
    {
        var doc = await Html.GetAsync(_client, "/");

        var script = doc.QuerySelector("script[type='application/ld+json']");
        Assert.NotNull(script);
        var person = JsonDocument.Parse(script!.TextContent).RootElement;
        Assert.Equal("https://schema.org", person.GetProperty("@context").GetString());
        Assert.Equal("Person", person.GetProperty("@type").GetString());
        Assert.Equal("Muhammad Kashif-Khan", person.GetProperty("name").GetString());
        Assert.Equal("https://mkkai.dev/", person.GetProperty("url").GetString());
        var profiles = person.GetProperty("sameAs").EnumerateArray().Select(p => p.GetString()).ToList();
        Assert.Contains("https://github.com/DynoAbd786", profiles);
        Assert.Contains("https://linkedin.com/in/dynoabd786", profiles);
    }

    [Fact]
    public async Task Project_pages_carry_no_person_data()
    {
        var doc = await Html.GetAsync(_client, "/projects/hireforge");

        Assert.Null(doc.QuerySelector("script[type='application/ld+json']"));
    }
}
