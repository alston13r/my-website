namespace my_website.Constants;

public static class DemoConstants
{

    public class WorkContainer
    {

        public required string Name { get; set; }
        public string? Demo { get; set; }
        public string? Repo { get; set; }

        public bool HasDemo => !string.IsNullOrWhiteSpace(Demo);
        public bool HasRepo => !string.IsNullOrWhiteSpace(Repo);

        public string? DemoLink => HasDemo ? $"https://alston13r.github.io/{Demo}/" : null;
        public string? RepoLink => HasRepo ? $"https://github.com/alston13r/{Repo}" : null;

    }

    public static readonly WorkContainer[] AllWork =
    [
        new() { Name = "Todo app", Demo = "todo", Repo = "todo" },
        new() { Name = "Hex color picker clone", Demo = "color-picker", Repo = "color-picker" },
        new() { Name = "Notepad", Demo = "notepad", Repo = "notepad" },
        new() { Name = "Learning SQL", Demo = "sql-tutorial", Repo = "sql-tutorial" },
        new() { Name = "Learning NEAT", Repo = "neat" },
        new() { Name = "Learning 3D graphics", Repo = "3d" },
    ];

    public static readonly WorkContainer[] AllDemos = [.. AllWork.Where(work => work.HasDemo)];
    public static readonly string[] DemoURLs = [.. AllDemos.Select(work => work.Demo!)];

}