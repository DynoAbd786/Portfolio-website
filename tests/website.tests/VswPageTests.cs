namespace website.tests;

// vsw, the stent simulation finished as a personal project, and its ties to the internship it came from
public class VswPageTests : IClassFixture<SiteFactory>
{
    private readonly HttpClient _client;

    public VswPageTests(SiteFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Page_links_to_the_source_and_to_the_internship()
    {
        var main = (await Html.GetAsync(_client, "/projects/vsw")).QuerySelector("main")!;

        Assert.NotNull(main.QuerySelector("a[href=\"https://github.com/DynoAbd786/vsw\"]"));
        Assert.NotNull(main.QuerySelector("a[href=\"/projects/medical-simulation\"]"));
    }

    [Fact]
    public async Task Page_says_it_is_not_for_clinical_use()
    {
        var main = (await Html.GetAsync(_client, "/projects/vsw")).QuerySelector("main")!;

        Assert.Contains("not for clinical use", main.TextContent);
    }

    [Fact]
    public async Task Every_picture_on_the_page_exists()
    {
        var main = (await Html.GetAsync(_client, "/projects/vsw")).QuerySelector("main")!;

        var pictures = main.QuerySelectorAll("img").Select(i => i.GetAttribute("src")!).ToList();
        Assert.Equal(3, pictures.Count);
        foreach (var src in pictures)
        {
            var response = await _client.GetAsync("/" + src);
            Assert.True(response.IsSuccessStatusCode, $"{src} returned {(int)response.StatusCode}");
        }
    }

    [Fact]
    public async Task Internship_page_points_to_where_the_work_was_finished()
    {
        var main = (await Html.GetAsync(_client, "/projects/medical-simulation")).QuerySelector("main")!;

        Assert.NotNull(main.QuerySelector("a[href=\"/projects/vsw\"]:not(.next-project)"));
    }

    [Fact]
    public async Task Internship_page_leads_on_to_vsw_as_the_next_project()
    {
        var doc = await Html.GetAsync(_client, "/projects/medical-simulation");

        Assert.Equal("/projects/vsw", doc.QuerySelector("a.next-project")!.GetAttribute("href"));
    }
}
