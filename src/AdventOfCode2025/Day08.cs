using System.Diagnostics;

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

            int result = sets.Select(s => s.Count).OrderDescending().Take(3).Aggregate((x, y) => x * y);

            Assert.Equal(66640, result);
        }

        [Fact]
        public void Part2()
        {
            List<Point3> boxes = File.ReadAllLines("Day08.txt").Select(line => Point3.Parse(line)).ToList();
            List<PotentialEdge> potentialEdges = new List<PotentialEdge>(boxes.Count * boxes.Count - 1);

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

            List<Point3Set> sets = new List<Point3Set>();
            PriorityQueue<PotentialEdge, double> queue = new PriorityQueue<PotentialEdge, double>(potentialEdges.Select(e => (e, e.Distance)));
            long result = 0;

            for (int i = 0; i < potentialEdges.Count; i++)
            {
                PotentialEdge edge = queue.Dequeue();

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

        // [Fact]
        void Part2Chuck()
        {
            List<Point3<long>> points = File.ReadAllLines("Day08.txt").Select(line => Point3<long>.Parse(line)).ToList();
            List<((int i, int j), double dist)> distances = new List<((int i, int j), double dist)>(points.Count * points.Count - 1);

            for (int i = 0; i < points.Count - 1; i++)
            {
                for (int j = i + 1; j < points.Count; j++)
                {
                    Point3<long> p0 = points[i];
                    Point3<long> p1 = points[j];
                    Point3<long> diff = p0 - p1;
                    Point3<long> squared = new Point3<long>(diff.X * diff.X, diff.Y * diff.Y, diff.Z * diff.Z);
                    double dist = Math.Sqrt(squared.X + squared.Y + squared.Z);
                    distances.Add(((i, j), dist));
                }
            }

            PriorityQueue<(int i, int j), double> queue = new PriorityQueue<(int i, int j), double>(
                distances.Select(d => (d.Item1, d.Item2)));

            List<List<int>> sets = new List<List<int>>();
            int?[] lookup = new int?[points.Count];
            long answer = 0;

            while (queue.TryDequeue(out var element, out _))
            {
                (int i, int j) = element;
                int? iSetIdx = lookup[i];
                int? jSetIdx = lookup[j];

                int setIdx;
                switch ((iSetIdx, jSetIdx))
                {
                    case (null, null):
                        setIdx = sets.Count;
                        sets.Add(new List<int> { i, j });
                        lookup[i] = setIdx;
                        lookup[j] = setIdx;
                        break;

                    case (int iIdx, null):
                        sets[iIdx].Add(j);
                        lookup[j] = iIdx;
                        setIdx = iIdx;
                        break;

                    case (null, int jIdx):
                        sets[jIdx].Add(i);
                        lookup[i] = jIdx;
                        setIdx = jIdx;
                        break;

                    case (int iIdx, int jIdx):
                        if (iIdx == jIdx)
                        {
                            continue;
                        }

                        (int src, int dst) = sets[iIdx].Count < sets[jIdx].Count
                            ? (iIdx, jIdx)
                            : (jIdx, iIdx);

                        List<int> srcVec = sets[src];
                        List<int> dstVec = sets[dst];

                        foreach (var idx in srcVec)
                        {
                            lookup[idx] = dst;
                        }
                        dstVec.AddRange(srcVec);
                        srcVec.Clear();
                        setIdx = dst;
                        break;
                }

                if (sets[setIdx].Count == points.Count)
                {
                    answer = points[i].X * points[j].X;
                    break;
                }
            }

            Assert.Equal(78894156, answer);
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