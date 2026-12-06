using System.Text.Json;
using website.Data;

namespace website.api.Services;

// What a page tells search engines and link previews about itself: App.razor writes it into <head>
public sealed record PageHead(string Title, string Description)
{
    public const string Site = "https://mkkai.dev";
    public const string Name = "Muhammad Kashif-Khan";

    // The picture a shared link shows, cut from the workshop still (tools/render-workshop-still.py)
    public const string Image = Site + "/images/share.jpg";
    public const string ImageAlt = "A 3D model of my workshop: a desk with two monitors, a robot, a bookcase and a whiteboard";

    private const string HomeDescription =
        "Software engineer and First-Class MEng CS & AI graduate (University of Leeds) building developer tools, AI systems and scientific software.";

    // Titles match each page's <PageTitle>, with my name added where the page leaves it out
    private static readonly Dictionary<string, PageHead> Pages = new()
    {
        ["/"] = new($"{Name} · Software Engineer", HomeDescription),
        ["/about"] = new($"About · {Name}",
            "I'm a software engineer with a First-Class MEng in Computer Science with AI from the University of Leeds. In my own time I'm building tools for working with AI coding agents."),
        ["/projects"] = new($"Work · {Name}",
            "Internships, coursework and things I've built on my own, across six fields."),
        ["/ai-integration"] = new($"AI on this site · {Name}",
            "This site has an assistant you can ask about my work, and an MCP server so your own AI agent can do the same."),
    };

    // A project page is described by its one-sentence result; anything else unknown reads as the homepage
    public static PageHead For(string path, IEnumerable<Project> projects)
    {
        if (Pages.TryGetValue(path, out var page)) return page;
        var project = projects.FirstOrDefault(p => p.ProjectUrl == path);
        return project is { Result.Length: > 0 }
            ? new($"{project.Title} · {Name}", project.Result)
            : Pages["/"];
    }

    // schema.org data on the homepage, so a search for my name ties this site to my profiles
    public static string PersonJson { get; } = JsonSerializer.Serialize(new Dictionary<string, object>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "Person",
        ["name"] = Name,
        ["url"] = Site + "/",
        ["image"] = Image,
        ["jobTitle"] = "Software Engineer",
        ["alumniOf"] = new Dictionary<string, object> { ["@type"] = "CollegeOrUniversity", ["name"] = "University of Leeds" },
        ["sameAs"] = new[] { "https://github.com/DynoAbd786", "https://linkedin.com/in/dynoabd786" },
    });
}
