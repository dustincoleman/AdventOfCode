using AdventOfCode.Common;

namespace AdventOfCode2026
{
    public class Day03
    {
        [Fact]
        public void Part1()
        {
            int answer = 0;
            Grid2<char> puzzle = PuzzleFile.ReadAsGrid("Day03.txt");

            foreach (Point2 pos in puzzle.AllPoints)
            {
                if (puzzle[pos] == '#')
                {
                    int bound = (puzzle.Bounds - pos).Min();
                    for (int width = 1; width < bound; width++)
                    {
                        Point2 p2 = pos + (width, 0);
                        Point2 p3 = pos + (0, width);
                        Point2 p4 = pos + width;

                        if (puzzle[p2] == '#' && puzzle[p3] == '#' && puzzle[p4] == '#')
                        {
                            answer++;
                        }
                    }
                }
            }
            
            Assert.Equal(380, answer);
        }

        [Fact]
        public void Part2()
        {
            int answer = 0;
            Grid2<char> puzzle = PuzzleFile.ReadAsGrid("Day03.txt");

            foreach (Point2 pos in puzzle.AllPoints)
            {
                int bound = (puzzle.Bounds - pos).Min();

                for (int width = 1; width < bound; width++)
                {
                    for (int rotate = 0; rotate < width; rotate++)
                    {
                        Point2 p1 = pos + (rotate, 0);

                        if (puzzle[p1] == '#')
                        {
                            Point2 p2 = pos + (width, rotate);
                            Point2 p3 = pos + (0, width - rotate);
                            Point2 p4 = pos + (width - rotate, width);

                            if (puzzle[p2] == '#' && puzzle[p3] == '#' && puzzle[p4] == '#')
                            {
                                answer++;
                            }
                        }
                    }
                }
            }

            Assert.Equal(1980, answer);
        }
    }
}
