namespace AdventOfCode2026;

public class Day05
{
    [Fact]
    public void Part1()
    {
        int answer = Solve(3);
        Assert.Equal(24948, answer);
    }

    [Fact]
    public void Part2()
    {
        int answer = Solve(int.MaxValue);
        Assert.Equal(37933554, answer);
    }

    static int Solve(int maxPresses)
    {
        string[] buttons = File.ReadAllText("Day05.txt").Split(' ').Select(s => s.Trim('[', ']')).ToArray();
        HashSet<int> unprocessed = new([0]);
        HashSet<int> outcomes = new();

        for (int press = 0; press < maxPresses && unprocessed.Count > 0; press++)
        {
            int[] states = unprocessed.ToArray();
            unprocessed.Clear();

            foreach (int state in states)
            {
                foreach (string button in buttons)
                {
                    int update = PressButton(button, state);
                    if (update < 10000 && outcomes.Add(update))
                    {
                        unprocessed.Add(update);
                    }
                }
            }
        }

        return outcomes.Sum();
    }

    static int PressButton(string button, int current) => button.Length switch
    {
        1 => current * 10 + button[0] - '0',
        2 => button[0] switch
        {
            '*' => current * (button[1] - '0'),
            '/' => current / (button[1] - '0'),
            _ => throw new Exception()
        },
        3 => int.Parse(Convert.ToString(current, 8)),
        4 => button switch
        {
            "bksp" => current / 10,
            _ => int.Parse(Convert.ToString(current).Replace(button[0], button[3]))
        },
        _ => throw new Exception()
    };
}
