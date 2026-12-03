using AdventOfCode.Common;

namespace AdventOfCode2026
{
    public class Day02
    {
        [Fact]
        public void Part1()
        {
            int answer = 0;
            char cur = 'r';

            foreach (char next in File.ReadAllText("Day02.txt"))
            {
                int delta = Position(next) - Position(cur);
                answer += delta > 0 ? delta : delta + 6;
                cur = next;
            }

            Assert.Equal(3798, answer);
        }

        [Fact]
        public void Part2()
        {
            int answer = File.ReadAllText("Day02.txt").Length * 6 - 5; // Assume every color is present
            Assert.Equal(6313, answer);
        }

        private int Position(char ch) => ch switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new Exception()
        };
    }
}
