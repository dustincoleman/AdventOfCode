namespace AdventOfCode2026;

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
                    if (puzzle[pos + (width, 0)] == '#' && 
                        puzzle[pos + (0, width)] == '#' && 
                        puzzle[pos + width] == '#')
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
                    if (puzzle[pos + (rotate, 0)] == '#' && 
                        puzzle[pos + (width, rotate)] == '#' && 
                        puzzle[pos + (0, width - rotate)] == '#' && 
                        puzzle[pos + (width - rotate, width)] == '#')
                    {
                        answer++;
                    }
                }
            }
        }

        Assert.Equal(1980, answer);
    }
}
