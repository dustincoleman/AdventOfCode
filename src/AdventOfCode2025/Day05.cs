namespace AdventOfCode2025
{
    public class Day05
    {
        [Fact]
        public void Part1()
        {
            string[][] puzzle = PuzzleFile.ReadAllLineGroups("Day05.txt");

            List<Range64> freshIngredients = Range64.MergeOverlap(puzzle[0].Select(Range64.Parse));

            int result = puzzle[1].Select(long.Parse).Count(id => freshIngredients.Any(r => r.Contains(id)));

            Assert.Equal(770, result);
        }

        [Fact]
        public void Part2()
        {
            string[][] puzzle = PuzzleFile.ReadAllLineGroups("Day05.txt");

            long result = Range64.MergeOverlap(puzzle[0].Select(Range64.Parse)).Sum(range => range.End - range.Begin + 1);

            Assert.Equal(357674099117260, result);
        }
    }
}