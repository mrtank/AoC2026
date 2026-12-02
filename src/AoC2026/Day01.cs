using Common;

namespace AoC_2026;

public class Day01 : BaseLibraryDay
{
    /// <summary>
    /// Since we're not using a base day, we need to override the year in every day class
    /// </summary>
    protected override int Year => 2026;

    private string[] _input;

    public Day01()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(string.Join(", ", _input.GroupBy(x => x).OrderByDescending(x => x.Count()).Take(3).Select(x => int.Parse(x.Key)).Aggregate((x, y) => x * y)));

    public override ValueTask<string> Solve_2() => new(string.Join(", ", _input.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Select(x => int.Parse(x.Key)).Aggregate((x, y) => x * y)));
}
