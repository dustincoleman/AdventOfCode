using AdventOfCode.Common;

namespace AdventOfCode2026
{
    public class Day02
    {
        [Fact]
        public void Part1()
        {
            Dictionary<string, int> map = ComputeDistances();
            char pos = 'r';
            int answer = 0;
            foreach (char next in File.ReadAllText("Day02.txt"))
            {
                answer += map[new string([pos, next])];
                pos = next;
            }

            Assert.Equal(3798, answer);
        }

        [Fact]
        public void Part2()
        {
            string program = File.ReadAllText("Day02.txt");

            Dictionary<char, Stack<char>> paths = ComputeMaxPaths();
            Dictionary<char, int> counts = program.Counts();
            Dictionary<string, int> map = ComputeDistances();

            char pos = 'r';
            int answer = 0;

            for (int i = 0; i < program.Length; i++)
            {
                char next = paths[pos].Peek();

                while (!counts.ContainsKey(next) || counts[next] == 0)
                {
                    paths[pos].Pop();
                    next = paths[pos].Peek();
                }
                
                answer += map[new string([pos, next])];
                counts[next]--;
                pos = next;
            }

            Assert.Equal(6313, answer);
        }

        private Dictionary<string, int> ComputeDistances()
        {
            string waypoints = "roygbv";
            Dictionary<string, int> map = new();
            for (int pos = 0; pos < waypoints.Length; pos++)
            {
                for (int i = 1; i <= waypoints.Length; i++)
                {
                    map.Add(new string([waypoints[pos], waypoints[(pos + i) % waypoints.Length]]), i);
                }
            }
            return map;
        }

        private Dictionary<char, Stack<char>> ComputeMaxPaths()
        {
            string waypoints = "roygbv";
            Dictionary<char, Stack<char>> paths = new();
            foreach (char ch in waypoints)
            {
                paths[ch] = new();
            }
            for (int pos = 0; pos < waypoints.Length; pos++)
            {
                for (int i = 1; i <= waypoints.Length; i++)
                {
                    paths[waypoints[pos]].Push(waypoints[(pos + i) % waypoints.Length]);
                }
            }
            return paths;
        }
    }
}
