using System;

namespace AdventOfCode2025
{
    public class Day03
    {
        [Fact]
        public void Part1()
        {
            long result = 0;

            foreach (int[] bank in File.ReadAllLines("Day03.txt").Select(str => str.Select(ch => int.Parse(ch.ToString())).ToArray()))
            {
                int max = 0;

                for (int i = 0; i < bank.Length - 1; i++)
                {
                    for (int j = i + 1; j < bank.Length; j++)
                    {
                        int temp = (bank[i] * 10) + bank[j];
                        max = Math.Max(max, temp);
                    }
                }

                result += max;
            }

            Assert.Equal(17113, result);
        }

        [Fact]
        public void Part2()
        {
            long result = 0;

            foreach (int[] bank in File.ReadAllLines("Day03.txt").Select(str => str.Select(ch => int.Parse(ch.ToString())).ToArray()))
            {
                int pos = 0;
                long max = 0;

                for (int i = 11; i >= 0; i--)
                {
                    int maxIdx = bank.Length - i;
                    
                    for (int j = pos + 1; j < maxIdx; j++)
                    {
                        if (bank[j] > bank[pos])
                        {
                            pos = j;
                        }
                    }

                    max *= 10;
                    max += bank[pos++];
                }

                result += max;
            }

            Assert.Equal(169709990062889, result);
        }
    }
}