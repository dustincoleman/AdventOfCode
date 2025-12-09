namespace AdventOfCode2025
{
    public class Day09
    {
        [Fact]
        public void Part1()
        {
            long result = 0;
            List<Point2> tiles = File.ReadAllLines("Day09.txt").Select(Point2.Parse).ToList();
            
            for (int i = 0; i < tiles.Count - 1; i++)
            {
                for (int j = i + 1; j < tiles.Count; j++)
                {
                    Point2 tile1 = tiles[i];
                    Point2 tile2 = tiles[j];
                    long area = Math.Abs((long)tile1.X - tile2.X + 1) * Math.Abs((long)tile1.Y - tile2.Y + 1);
                    result = Math.Max(area, result);
                }
            }

            Assert.Equal(4745816424, result);
        }

        [Fact]
        public void Part2()
        {
            long result = 0;
            List<Point2> tiles = File.ReadAllLines("Day09.txt").Select(Point2.Parse).ToList();

            List<Line2> permiter = new List<Line2<int>>(tiles.Count + 1);

            for (int i = 0; i < tiles.Count - 1; i++)
            {
                permiter.Add(new Line2<int>(tiles[i], tiles[i + 1]));
            }

            permiter.Add(new Line2(tiles[tiles.Count - 1], tiles[0]));

            for (int i = 0; i < tiles.Count - 1; i++)
            {
                for (int j = i + 1; j < tiles.Count; j++)
                {
                    Point2 tile1 = tiles[i];
                    Point2 tile2 = tiles[j];
                    
                    // Assume there are interior points.
                    if (Math.Abs(tile1.X - tile2.X) > 1 && Math.Abs(tile1.Y - tile2.Y) > 1)
                    {
                        bool Intersects(Rect2 r, Line2 l)
                        {
                            if (l.First >= l.Second)
                            {
                                l = l.Reverse();
                            }

                            Rect2 lRect = new Rect2(l.First, l.Second);
                            return lRect.Intersects(r);
                        }

                        bool failed = false;
                        Rect2 rect = new Rect2(Point2.Min(tile1, tile2) + Point2.One, Point2.Max(tile1, tile2) - Point2.One);

                        foreach (Line2 line in permiter)
                        {
                            if (Intersects(rect, line))
                            {
                                failed = true;
                                break;
                            }
                        }

                        if (!failed)
                        {
                            long area = (Math.Abs((long)tile1.X - tile2.X) + 1) * (Math.Abs((long)tile1.Y - tile2.Y) + 1);
                            result = Math.Max(area, result);
                        }
                    }

                }
            }

            Assert.Equal(1351617690, result);
        }
    }
}