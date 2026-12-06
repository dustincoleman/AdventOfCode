namespace AdventOfCode2026;

public class Day06
{
    [Fact]
    public void Part1()
    {
        Grid2<int> grid = ComputeGrid();
        int answer = grid[grid.Bounds / 2];
        Assert.Equal(987, answer);
    }

    [Fact]
    public void Part2()
    {
        Point2 pos1 = (47, 30);
        Point2 pos2 = (29, 59);
        Point2 pos3 = (56, 35);
        int answerVal = 2026;

        Grid2<int> grid = ComputeGrid();
        Point2 answer = Point2.Zero;

        Point2 pos2Offset = pos2 - pos1;
        Point2 pos3Offset = pos3 - pos1;

        foreach (Grid2<int> orientation in grid.Orientations())
        {
            Point2 pos = orientation.AllPoints.Single(p => orientation[p] == 1);

            if (orientation.InBounds(pos + pos2Offset) && 
                orientation.InBounds(pos + pos3Offset) && 
                orientation[pos + pos2Offset] == 2 && 
                orientation[pos + pos3Offset] == 3)
            {
                answer = orientation.AllPoints.Single(p => orientation[p] == answerVal) - pos + pos1;
                break;
            }
        }

        Assert.Equal("31,53", $"{answer.X},{answer.Y}");
    }

    private Grid2<int> ComputeGrid()
    {
        AutoDictionary<int, HashSet<int>> autoMap = new();

        foreach (string lineText in File.ReadAllLines("Day06.txt"))
        {
            int[] line = lineText.Split(['-', ',']).Select(int.Parse).ToArray();
            for (int i = 1; i < line.Length; i++)
            {
                autoMap[line[0]].Add(line[i]);
                autoMap[line[i]].Add(line[0]);
            }
        }

        Dictionary<int, HashSet<int>> map = autoMap.Dictionary;
        int size = Convert.ToInt32(Math.Sqrt(map.Count));
        Grid2<int> grid = new(Point2.One * size);

        grid[0, 0] = map.First(kvp => kvp.Value.Count == 2).Key;
        grid[0, 1] = map[grid[0, 0]].First();
        grid[1, 0] = map[grid[0, 0]].Skip(1).Single();

        for (int i = 2; i < size; i++)
        {
            grid[0, i] = map[grid[0, i - 1]].Single(n => n != grid[0, i - 2] && map[n].Count < 4);
            grid[i, 0] = map[grid[i - 1, 0]].Single(n => n != grid[i - 2, 0] && map[n].Count < 4);
        }

        foreach (Point2 pt in Points.AllIn(Point2.One, grid.Bounds))
        {
            grid[pt] = map[grid[pt - Point2.UnitX]].Intersect(map[grid[pt - Point2.UnitY]]).Where(n => n != grid[pt - Point2.One]).Single();
        }

        return grid;
    }
}
