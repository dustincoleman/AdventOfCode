namespace AdventOfCode2025
{
    public class Day04
    {
        [Fact]
        public void Part1()
        {
            long result = 0;
            Grid2<RollInfo> grid = PuzzleFile.ReadAsGrid("Day04.txt", ch => new RollInfo() { IsRoll = (ch == '@') });

            foreach (Point2 point in grid.AllPoints)
            {
                if (grid[point].IsRoll && grid.Surrounding(point).Count(info => info.IsRoll) < 4)
                {
                    result++;
                }
            }

            Assert.Equal(1537, result);
        }

        [Fact]
        public void Part2()
        {
            long result = 0;
            Grid2<RollInfo> grid = PuzzleFile.ReadAsGrid("Day04.txt", ch => new RollInfo() { IsRoll = (ch == '@') });
            int removed = int.MaxValue;

            while (removed > 0)
            {
                removed = 0;

                foreach (Point2 point in grid.AllPoints)
                {
                    if (grid[point].IsRoll && grid.Surrounding(point).Count(info => info.IsRoll) < 4)
                    {
                        grid[point].CanReach = true;
                    }
                }

                foreach (Point2 point in grid.AllPoints)
                {
                    if (grid[point].CanReach)
                    {
                        grid[point].IsRoll = false;
                        grid[point].CanReach = false;
                        removed++;
                    }
                }

                result += removed;
            }

            Assert.Equal(8707, result);
        }

        private class RollInfo
        {
            internal bool IsRoll;
            internal bool CanReach;
        }
    }
}