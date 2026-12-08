using System.Diagnostics;
using System.Security.Cryptography;

namespace AdventOfCode2026;

public class Day07
{
    [Fact]
    public void Part1()
    {
        Dictionary<string, string[]> rawInput = new();

        foreach (string line in File.ReadAllLines("Day07.txt"))
        {
            string[] outer = line.Split([' '], 3);
            string[] inner = outer[2].Split(' ');
            rawInput[outer[0]] = inner;
        }

        Dictionary<string, Point2> cache = new();

        Point2 getPosition(string location)
        {
            if (!cache.TryGetValue(location, out Point2 position))
            {
                string[] raw = rawInput[location];
                position = raw[0] switch
                {
                    "at" => Point2.Parse(raw[1]),
                    "between" => (getPosition(raw[1]) + getPosition(raw[3])) / 2,
                    _ => Point2.Parse(raw[0]) + getPosition(raw[2])
                };
                cache.Add(location, position);
            }
            return position;
        }

        Point2 answer = getPosition("SHOVEL");
        Assert.Equal("14500,16325", $"{answer.X},{answer.Y}");
    }

    record Entry(string Name);

    [DebuggerDisplay("{Name,nq} is at {Position}")] 
    record At(string Name, Point2 Position) : Entry(Name);

    [DebuggerDisplay("{Name,nq} is between {Left,nq} and {Right,nq}")] 
    record Between(string Name, string Left, string Right) : Entry(Name);

    [DebuggerDisplay("{Name,nq} is {Delta} from {From,nq}")] 
    record Offset(string Name, string From, Point2 Delta) : Entry(Name);

    [Fact(Skip = "Not finished")]
    public void Part2()
    {
        // Parse into data model
        List<Entry> entries = new();
        HashSet<string> allNames = new();
        foreach (string line in File.ReadAllLines("Day07.txt"))
        {
            string[] split = line.Split(' ');
            if (split[2] == "at")
            {
                entries.Add(new At(split[0], Point2.Parse(split[3])));
                allNames.Add(split[0]);
            }
            else if (split[2] == "between")
            {
                entries.Add(new Between(split[0], split[3], split[5]));
                allNames.Add(split[0]);
                allNames.Add(split[3]);
                allNames.Add(split[5]);
            }
            else
            {
                entries.Add(new Offset(split[0], split[4], Point2.Parse(split[2])));
                allNames.Add(split[0]);
                allNames.Add(split[4]);
            }
        }
        entries.Sort((left, right) => left.Name.CompareTo(right.Name)); // for easy debug viewing

        // Process the known points
        Dictionary<string, Point2> pointByName = new();
        AutoDictionary<Point2, List<string>> namesByPointAuto = new();
        Dictionary<Point2, List<string>> namesByPoint = namesByPointAuto.Dictionary;
        Queue<Entry?> unprocessed = new();
        foreach (Entry entry in entries)
        {
            if (entry is At at)
            {
                pointByName.Add(at.Name, at.Position);
                namesByPointAuto[at.Position].Add(at.Name);
            }
            else
            {
                unprocessed.Enqueue(entry);
            }
        }
        unprocessed.Enqueue(null);

        while (unprocessed.TryDequeue(out Entry? entry) && entry != null)
        {
            if (entry is Offset offset)
            {
                if (pointByName.ContainsKey(offset.Name) != pointByName.ContainsKey(offset.From))
                {
                    if (pointByName.TryGetValue(offset.Name, out Point2 namePoint))
                    {
                        Point2 point = namePoint - offset.Delta;
                        pointByName.Add(offset.From, point);
                        namesByPointAuto[point].Add(offset.From);
                    }
                    else if (pointByName.TryGetValue(offset.From, out Point2 fromPoint))
                    {
                        Point2 point = fromPoint + offset.Delta;
                        pointByName.Add(offset.Name, point);
                        namesByPointAuto[point].Add(offset.Name);
                    }
                }
                if (!pointByName.ContainsKey(offset.Name) || !pointByName.ContainsKey(offset.From))
                {
                    unprocessed.Enqueue(entry);
                }
            }
            else
            {
                unprocessed.Enqueue(entry);
            }
        }
        unprocessed.Enqueue(null);

        while (unprocessed.TryDequeue(out Entry? entry) && entry != null)
        {
            if (entry is Between between)
            {
                bool containsName = pointByName.TryGetValue(between.Name, out Point2 namePoint);
                bool containsLeft = pointByName.TryGetValue(between.Left, out Point2 leftPoint);
                bool containsRight = pointByName.TryGetValue(between.Right, out Point2 rightPoint);

                if (containsLeft && containsName && !containsRight)
                {
                    rightPoint = namePoint + (namePoint - leftPoint);
                    pointByName.Add(between.Right, rightPoint);
                    namesByPointAuto[rightPoint].Add(between.Right);
                    containsRight = true;
                }
                if (containsName && containsRight && !containsLeft)
                {
                    leftPoint = namePoint - (rightPoint - namePoint);
                    pointByName.Add(between.Left, leftPoint);
                    namesByPointAuto[leftPoint].Add(between.Left);
                    containsLeft = true;
                }
                if (containsLeft && containsRight && !containsName)
                {
                    namePoint = (leftPoint + rightPoint) / 2;
                    pointByName.Add(between.Name, namePoint);
                    namesByPointAuto[namePoint].Add(between.Name);
                    containsName = true;
                }
                if (!containsName || !containsLeft || !containsRight)
                {
                    unprocessed.Enqueue(entry);
                }
            }
            else
            {
                unprocessed.Enqueue(entry);
            }
        }
        unprocessed.Enqueue(null);

        Point2 answer = Point2.MinValue;
        Assert.Equal("0,0", $"{answer.X},{answer.Y}");
    }
}
