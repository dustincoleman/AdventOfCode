namespace AdventOfCode2026;

public class Day04
{
    [Fact]
    public void Part1()
    {
        int answer = 0;
        foreach (string line in File.ReadAllLines("Day04.txt"))
        {
            answer += ResolveBarcodeToken(line);
        }
        Assert.Equal(7979, answer);
    }

    [Fact]
    public void Part2()
    {
        string code = string.Concat(File.ReadAllLines("Day04.txt"));
        int answer = ResolveBarcodeToken(code);
        Assert.Equal(1724, answer);
    }

    private int ResolveBarcodeToken(string code)
    {
        for (int len = 1; true; len++)
        {
            int pos = 0;
            char[] buffer = new char[len];
            
            for (; pos < code.Length; pos++)
            {
                if (code[pos] != '?')
                {
                    if (buffer[pos % len] != '\0' && code[pos] != buffer[pos % len])
                    {
                        break;
                    }

                    buffer[pos % len] = code[pos];
                }
            }

            if (pos == code.Length)
            {
                return len;
            }
        }

        throw new Exception();
    }
}
