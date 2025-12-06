namespace AdventOfCode2025
{
    public class Day05
    {
        [Fact]
        public void Part1()
        {
            long result = 0;

            string[][] puzzle = PuzzleFile.ReadAllLineGroups("Day05.txt");

            List<Range64> freshIngredients = Range64.MergeOverlap(puzzle[0].Select(line =>
            {
                string[] split = line.Split('-');
                return new Range64(long.Parse(split[0]), long.Parse(split[1]));
            }));

            foreach (long id in puzzle[1].Select(long.Parse))
            {
                if (freshIngredients.Any(r => r.Contains(id)))
                {
                    result++;
                }
            }

            Assert.Equal(770, result);
        }

        [Fact]
        public void Part2()
        {
            long result = 0;

            string[][] puzzle = PuzzleFile.ReadAllLineGroups("Day05.txt");

            List<Range64> freshIngredients = Range64.MergeOverlap(puzzle[0].Select(line =>
            {
                string[] split = line.Split('-');
                return new Range64(long.Parse(split[0]), long.Parse(split[1]));
            }));

            result = freshIngredients.Sum(range => range.End - range.Begin + 1);

            Assert.Equal(357674099117260, result);
        }
    }
}