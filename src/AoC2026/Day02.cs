using Common;
using System.Text;

namespace AoC_2026;

public class Day02 : BaseLibraryDay
{
    /// <summary>
    /// Since we're not using a base day, we need to override the year in every day class
    /// </summary>
    protected override int Year => 2026;

    private Dictionary<char, Dictionary<char, int>> _distances = new();

    private string _input;

    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
        _distances['r'] = new Dictionary<char, int> { ['o'] = 1, ['y'] = 2, ['g'] = 3, ['b'] = 4, ['v'] = 5, ['r'] = 6 };
        var prev = 'r';
        foreach (var c in new[] { 'o', 'y', 'g', 'b', 'v' })
        {
            _distances[c] = new Dictionary<char, int>();
            foreach (char c2 in _distances[prev].Keys)
            {
                _distances[c][c2] = _distances[prev][c2] - 1;
            }
            _distances[c][c] = 6;
            prev = c;
        }
    }

    public override ValueTask<string> Solve_1() => new(Solution1().ToString());

    private int Solution1()
    {
        var prev = 'r';
        var sum = 0;
        foreach (var c in _input)
        {
            sum += _distances[prev][c];
            prev = c;
        }
        return sum;
    }

    public override ValueTask<string> Solve_2() => new(Solution2().ToString());

    private int Solution2()
    {
        StringBuilder changed = new();
        foreach (var kvp in _distances['r'].OrderByDescending(kvp => kvp.Value))
        {
            changed.Append(kvp.Key, _input.Count(c => c == kvp.Key));
        }
        _input = changed.ToString();
        return Solution1();
    }
}