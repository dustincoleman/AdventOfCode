namespace AdventOfCode2026;

public class Day08
{
    [Fact]
    public void Part1()
    {
        string[] lines = File.ReadAllLines("Day08.txt");
        string seed = lines[0].Split(' ')[1];
        int passwordPos = int.Parse(lines[1].Split(' ')[2]) - 1;
        int passwordLen = int.Parse(lines[2].Split(' ')[2]);
        int totalLen = passwordPos + passwordLen;

        string buffer = seed;
        for (int n = 1; buffer.Length < totalLen; n++)
        {
            Stack<char> stack = new();
            for (int i = 0; i < n; i++)
            {
                stack.Push(buffer[i + n - 1]);
            }
            buffer = buffer + new string(stack.ToArray());
        }

        string answer = buffer.Substring(passwordPos, passwordLen);
        Assert.Equal("kmtfcdmtqtqwcdmk", answer);
    }

    [Fact]
    public void Part2()
    {
        string[] lines = File.ReadAllLines("Day08.txt");
        string seed = lines[0].Split(' ')[1];
        long passwordPos = long.Parse(lines[1].Split(' ')[2]) - 1 + 100000000000000;
        int passwordLen = int.Parse(lines[2].Split(' ')[2]);
        long totalLen = passwordPos + passwordLen;

        long l = 1;
        List<long> positions = new(15_000_000) { seed.Length };
        List<long> destinations = new(15_000_000) { 0 };
        
        for (int i = 1; l < totalLen; i++)
        {
            positions.Add(l + seed.Length);
            destinations.Add(2 * i);
            l += i + 1;
        }

        Dictionary<long, char> map = new();

        for (int i = 0; i < seed.Length; i++)
        {
            map[i] = seed[i];
        }

        char getPos(long pos)
        {
            if (map.TryGetValue(pos, out char ch))
                return ch;

            int idx = positions.BinarySearch(pos);
            if (idx < 0)
                idx = ~idx - 1;

            long offset = positions[idx];
            long dest = destinations[idx];

            long diff = pos - offset;
            ch = getPos(dest - diff);
            map.Add(pos, ch);
            return ch;
        }

        List<char> answerChars = new();

        for (int i = 0; i < passwordLen; i++)
        {
            answerChars.Add(getPos(passwordPos + i));
        }
        
        string answer = new string(answerChars.ToArray());
        Assert.Equal("cftmkfqwmdcmkfqw", answer);
    }
}
