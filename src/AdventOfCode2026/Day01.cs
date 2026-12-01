namespace AdventOfCode2026
{
    public class Day01
    {
        [Fact]
        public void Part1()
        {
            Dictionary<int, int> countsById = new();
            foreach (int i in File.ReadAllLines("Day01.txt").Select(int.Parse))
            {
                countsById[i] = countsById.GetValueOrDefault(i) + 1;
            }
            int answer = countsById.OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key).Aggregate((x, y) => x * y);
            Assert.Equal(66505852, answer);
        }

        [Fact]
        public void Part2()
        {
            Dictionary<int, int> countsById = new();
            foreach (int i in File.ReadAllLines("Day01.txt").Select(int.Parse))
            {
                countsById[i] = countsById.GetValueOrDefault(i) + 1;
            }
            int answer = countsById.OrderBy(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key).Aggregate((x, y) => x * y);
            Assert.Equal(192262290, answer);
        }
    }
}
