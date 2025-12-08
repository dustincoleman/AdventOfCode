namespace AdventOfCode2025
{
    public class Day07
    {
        [Fact]
        public void Part1()
        {
            long result = 0;
            Grid2<char> puzzle = PuzzleFile.ReadAsGrid("Day07.txt");

            for (int y = 1; y < puzzle.Bounds.Y; y++)
            {
                for (int x = 0; x < puzzle.Bounds.X; x++)
                {
                    Point2 pt = (x, y);
                    char above = puzzle[pt - Point2.UnitY];

                    if (above == 'S' || above == '|')
                    {
                        if (puzzle[pt] == '.')
                        {
                            puzzle[pt] = '|';
                        }
                        else if (puzzle[pt] == '^')
                        {
                            puzzle[pt - Point2.UnitX] = '|';
                            puzzle[pt + Point2.UnitX] = '|';
                            result++;
                        }
                    }
                }
            }

            Assert.Equal(1651, result);
        }

        [Fact]
        public void Part2()
        {
            Grid2<Position> puzzle = PuzzleFile.ReadAsGrid("Day07.txt", ch => new Position() { Char = ch, Count = (ch == 'S') ? 1 : 0 });

            for (int y = 1; y < puzzle.Bounds.Y; y++)
            {
                for (int x = 0; x < puzzle.Bounds.X; x++)
                {
                    Point2 pt = (x, y);
                    long count = puzzle[pt - Point2.UnitY].Count;

                    if (count > 0)
                    {
                        if (puzzle[pt].Char == '^')
                        {
                            puzzle[pt - Point2.UnitX].Count += count;
                            puzzle[pt + Point2.UnitX].Count += count;
                        }
                        else
                        {
                            puzzle[pt].Count += count;
                        }
                    }
                }
            }


            long result = puzzle.Rows.Last().Sum(pos => pos.Count);
            Assert.Equal(108924003331749, result);
        }

        private class Position()
        {
            internal char Char;
            internal long Count = 0;

            public override string ToString()
            {
                return Count.ToString();
            }
        }
    }
}