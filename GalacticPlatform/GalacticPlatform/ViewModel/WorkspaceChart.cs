namespace ThePlatformCore.ViewModel;

public sealed record WorkspaceChartSeries(string Name, IReadOnlyList<int> Values);

public sealed record WorkspaceChart(string Engine, string Title, string Description, IReadOnlyList<string> Labels,
    IReadOnlyList<WorkspaceChartSeries> Series)
{
    public bool HasData => Series.Any(series => series.Values.Any(value => value > 0));

    internal static WorkspaceChart ModuleStatus(int active, int inactive) =>
        new("c3", "Module status", "Active and inactive definitions", ["Active", "Inactive"],
            [new WorkspaceChartSeries("Modules", [active, inactive])]);

    internal static WorkspaceChart Breakdown(string title, string description, string seriesName,
        IEnumerable<(string? Label, int Count)> values)
    {
        var groups = values.GroupBy(item => string.IsNullOrWhiteSpace(item.Label) ? "Unspecified" : item.Label.Trim(),
            StringComparer.OrdinalIgnoreCase)
            .Select(group => (Label: group.Key, Count: group.Sum(item => item.Count)))
            .OrderByDescending(group => group.Count).ThenBy(group => group.Label).ToList();
        if (groups.Count > 7)
        {
            var remainder = groups.Skip(6).Sum(group => group.Count);
            groups.RemoveRange(6, groups.Count - 6);
            groups.Add(("Other types", remainder));
        }

        return new("d3", title, description, groups.Select(group => group.Label).ToList(),
            [new WorkspaceChartSeries(seriesName, groups.Select(group => group.Count).ToList())]);
    }
}
