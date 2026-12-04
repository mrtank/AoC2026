using Common;
using System.Text;

namespace AoC_2026;

public class Day03 : BaseLibraryDay
{
    /// <summary>
    /// Since we're not using a base day, we need to override the year in every day class
    /// </summary>
    protected override int Year => 2026;

    private int _x;
    private int _y;
    private List<List<bool>> _grid;

    public Day03()
    {
        var first = true;
        _grid = [];
        foreach(var line in File.ReadAllLines(InputFilePath))
        {
            var newRow = new List<bool>();
            if (first)
            {
                _x = line.Length;
                first = false;
            }
            foreach (var c in line)
            {
                newRow.Add(c == '#');
            }
            _grid.Add(newRow);
            _y++;
        }
    }

    public override ValueTask<string> Solve_1() => new(Solution1().ToString());

    private int Solution1()
    {
        var sum = 0;
        for (int i = 0; i < _y; i++)
        {
            for (int j = 0; j < _x; j++)
            {
                for (int k = 1; j + k < _x && i + k < _y; k++)
                {
                    if (_grid[i][j] && _grid[i][j + k] && _grid[i + k][j] && _grid[i + k][j + k])
                    {
                        sum++;
                    }
                }
            }
        }
        return sum;
    }

    public override ValueTask<string> Solve_2() => new(Solution2().ToString());

    private int Solution2()
    {
        return 0;
    }
}