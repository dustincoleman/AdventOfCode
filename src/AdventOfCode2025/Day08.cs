using System.Linq;

namespace AdventOfCode2025
{
    public class Day08
    {
        [Fact]
        public void Part1()
        {
            List<JunctionBox> boxes = File.ReadAllLines("Day08.txt").Select(line => new JunctionBox() { Location = Point3.Parse(line) }).ToList();
            List<PotentialEdge> potentialEdges = new List<PotentialEdge>();

            double Dist(JunctionBox first, JunctionBox second)
            {
                long x = Math.Abs(second.Location.X - first.Location.X);
                long y = Math.Abs(second.Location.Y - first.Location.Y);
                long z = Math.Abs(second.Location.Z - first.Location.Z);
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

                Point3Set? firstSet = sets.FirstOrDefault(s => s.Contains(edge.First.Location));
                Point3Set? secondSet = sets.FirstOrDefault(s => s.Contains(edge.Second.Location));

                if (firstSet == null && secondSet == null)
                {
                    sets.Add([edge.First.Location, edge.Second.Location]);
                }
                else if (firstSet == null)
                {
                    secondSet!.Add(edge.First.Location);
                }
                else if (secondSet == null)
                {
                    firstSet!.Add(edge.Second.Location);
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
            List<JunctionBox> boxes = File.ReadAllLines("Day08.txt").Select(line => new JunctionBox() { Location = Point3.Parse(line) }).ToList();
            List<PotentialEdge> potentialEdges = new List<PotentialEdge>();

            double Dist(JunctionBox first, JunctionBox second)
            {
                long x = Math.Abs(second.Location.X - first.Location.X);
                long y = Math.Abs(second.Location.Y - first.Location.Y);
                long z = Math.Abs(second.Location.Z - first.Location.Z);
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

                Point3Set? firstSet = sets.FirstOrDefault(s => s.Contains(edge.First.Location));
                Point3Set? secondSet = sets.FirstOrDefault(s => s.Contains(edge.Second.Location));

                if (firstSet == null && secondSet == null)
                {
                    sets.Add([edge.First.Location, edge.Second.Location]);
                }
                else if (firstSet == null)
                {
                    secondSet!.Add(edge.First.Location);
                }
                else if (secondSet == null)
                {
                    firstSet!.Add(edge.Second.Location);
                }
                else if (firstSet != secondSet)
                {
                    sets.Remove(firstSet);
                    sets.Remove(secondSet);
                    sets.Add([.. firstSet, .. secondSet]);
                }

                if (sets.Count == 1 && sets[0].Count == boxes.Count)
                {
                    result = edge.First.Location.X * edge.Second.Location.X;
                    break;
                }
            }

            Assert.Equal(78894156, result);
        }

        private class JunctionBox
        {
            internal Point3 Location;
        }

        private class PotentialEdge : IComparable<PotentialEdge>
        {
            internal JunctionBox First;
            internal JunctionBox Second;
            internal double Distance;

            public int CompareTo(PotentialEdge? other)
            {
                return Distance.CompareTo(other!.Distance);
            }
        }
    }
}