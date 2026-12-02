using AdventOfCode.Common;

namespace AdventOfCode2026
{
    public class Day01
    {
        [Fact]
        public void Part1()
        {
            int answer = File.ReadAllLines("Day01.txt").Select(int.Parse).Counts().OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key).Product();
            Assert.Equal(66505852, answer);
        }

        [Fact]
        public void Part2()
        {
            int answer = File.ReadAllLines("Day01.txt").Select(int.Parse).Counts().OrderBy(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key).Product();
            Assert.Equal(192262290, answer);
        }
    }
}
