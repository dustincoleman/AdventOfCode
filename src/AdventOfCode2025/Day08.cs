using System.Linq;

namespace AdventOfCode2025
{
    public class Day08
    {
        [Fact]
        public void Part1()
        {
            List<Point3> boxes = File.ReadAllLines("Day08.txt").Select(line => Point3.Parse(line)).ToList();
            List<PotentialEdge> potentialEdges = new List<PotentialEdge>();

            double Dist(Point3 first, Point3 second)
            {
                long x = Math.Abs(second.X - first.X);
                long y = Math.Abs(second.Y - first.Y);
                long z = Math.Abs(second.Z - first.Z);
                return Math.Sqrt((x * x) + (y * y) + (z * z));
            }

            for (int i = 0; i < boxes.Count - 1; i++)
            {
                for (int j = i + 1; j < boxes.Count; j++)
                {
                    potentialEdges.Add(new PotentialEdge() { First = boxes[i], Second = boxes[j], Distance = Dist(boxes[i], boxes[j]) });
                }
            }

            potentialEdges.Sort();

            List<Point3Set> sets = new List<Point3Set>();

            for (int i = 0; i < 1000; i++)
            {
                PotentialEdge edge = potentialEdges[i];

                Point3Set? firstSet = sets.FirstOrDefault(s => s.Contains(edge.First));
                Point3Set? secondSet = sets.FirstOrDefault(s => s.Contains(edge.Second));

                if (firstSet == null && secondSet == null)
                {
                    sets.Add([edge.First, edge.Second]);
                }
                else if (firstSet == null)
                {
                    secondSet!.Add(edge.First);
                }
                else if (secondSet == null)
                {
                    firstSet!.Add(edge.Second);
                }
                else if (firstSet != secondSet)
                {
                    sets.Remove(firstSet);
                    sets.Remove(secondSet);
                    sets.Add([.. firstSet, .. secondSet]);
                }
            }

            int result = 1;

            foreach (int size in sets.Select(s => s.Count).OrderByDescending(i => i).Take(3))
            {
                result *= size;
            }

            Assert.Equal(66640, result);
        }

        [Fact]
        public void Part2()
        {
            List<Point3> boxes = File.ReadAllLines("Day08.txt").Select(line => Point3.Parse(line)).ToList();
            List<PotentialEdge> potentialEdges = new List<PotentialEdge>();

            double Dist(Point3 first, Point3 second)
            {
                long x = Math.Abs(second.X - first.X);
                long y = Math.Abs(second.Y - first.Y);
                long z = Math.Abs(second.Z - first.Z);
                return Math.Sqrt((x * x) + (y * y) + (z * z));
            }

            for (int i = 0; i < boxes.Count - 1; i++)
            {
                for (int j = i + 1; j < boxes.Count; j++)
                {
                    potentialEdges.Add(new PotentialEdge() { First = boxes[i], Second = boxes[j], Distance = Dist(boxes[i], boxes[j]) });
                }
            }

            potentialEdges.Sort();

            List<Point3Set> sets = new List<Point3Set>();
            long result = 0;

            for (int i = 0; i < potentialEdges.Count; i++)
            {
                PotentialEdge edge = potentialEdges[i];

                Point3Set? firstSet = sets.FirstOrDefault(s => s.Contains(edge.First));
                Point3Set? secondSet = sets.FirstOrDefault(s => s.Contains(edge.Second));

                if (firstSet == null && secondSet == null)
                {
                    sets.Add([edge.First, edge.Second]);
                }
                else if (firstSet == null)
                {
                    secondSet!.Add(edge.First);
                }
                else if (secondSet == null)
                {
                    firstSet!.Add(edge.Second);
                }
                else if (firstSet != secondSet)
                {
                    sets.Remove(firstSet);
                    sets.Remove(secondSet);
                    sets.Add([.. firstSet, .. secondSet]);
                }

                if (sets.Count == 1 && sets[0].Count == boxes.Count)
                {
                    result = edge.First.X * edge.Second.X;
                    break;
                }
            }

            Assert.Equal(78894156, result);
        }

        private class PotentialEdge : IComparable<PotentialEdge>
        {
            internal Point3 First;
            internal Point3 Second;
            internal double Distance;

            public int CompareTo(PotentialEdge? other)
            {
                return Distance.CompareTo(other!.Distance);
            }
        }
    }
}