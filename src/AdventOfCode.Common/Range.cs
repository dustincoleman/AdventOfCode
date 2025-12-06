using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Common
{
    public class Range<T> : IComparable<Range<T>> where T : INumber<T>
    {
        public readonly T Begin;
        public readonly T End;

        public Range(T begin, T end)
        {
            if (begin > end) throw new ArgumentOutOfRangeException();
            Begin = begin;
            End = end;
        }

        public static Range<T> Parse(string input)
        {
            string[] split = input.Split('-');
            return new Range<T>(T.Parse(split[0], null), T.Parse(split[1], null));
        }

        public static List<Range<T>> MergeOverlap(IEnumerable<Range<T>> input)
        {
            List<Range<T>> inputList = input.ToList();
            List<Range<T>> merged = new List<Range<T>>();

            if (inputList.Count == 0)
            {
                return merged;
            }

            inputList.Sort();

            Range<T> current = inputList[0];

            for (int i = 1; i < inputList.Count; i++)
            {
                if (current.Overlaps(inputList[i]))
                {
                    current = current.Merge(inputList[i]);
                }
                else
                {
                    merged.Add(current);
                    current = inputList[i];
                }
            }

            merged.Add(current);

            return merged;
        }

        public bool Contains(T i)
        {
            return (i >= Begin && i <= End);
        }

        public bool Contains(Range<T> other)
        {
            return (other.Begin >= Begin && other.End <= End);
        }

        public bool Overlaps(Range<T> other)
        {
            return (T.Max(Begin, other.Begin) <= T.Min(End, other.End));
        }

        public Range<T> Merge(Range<T> other)
        {
            if (!Overlaps(other)) throw new ArgumentException();
            return new Range<T>(T.Min(Begin, other.Begin), T.Max(End, other.End));
        }

        public int CompareTo(Range<T> other)
        {
            int cmp = Begin.CompareTo(other.Begin);

            if (cmp == 0)
            {
                cmp = End.CompareTo(other.End);
            }

            return cmp;
        }
    }
}
