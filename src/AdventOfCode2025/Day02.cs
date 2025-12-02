using System;

namespace AdventOfCode2025
{
    public class Day02
    {
        [Fact]
        public void Part1()
        {
            long result = 0;

            foreach (long[] range in File.ReadAllText("Day02.txt").Split(',').Select(r => r.Split('-').Select(i => long.Parse(i)).ToArray()))
            {
                for (long id = range[0]; id <= range[1]; id++)
                {
                    string str = id.ToString();
                    
                    if (str.Length % 2 == 0)
                    {
                        int halfLen = str.Length / 2;
                        
                        if (str.Substring(0, halfLen) == str.Substring(halfLen, halfLen))
                        {
                            result += id;
                        }
                    }
                }
            }

            Assert.Equal(28846518423, result);
        }

        [Fact]
        public void Part2()
        {
            long result = 0;

            foreach (long[] range in File.ReadAllText("Day02.txt").Split(',').Select(r => r.Split('-').Select(i => long.Parse(i)).ToArray()))
            {
                for (long id = range[0]; id <= range[1]; id++)
                {
                    string str = id.ToString();
                    int halfLen = str.Length / 2;

                    for (int segmentLength = 1; segmentLength <= halfLen; segmentLength++)
                    {
                        if (str.Length % segmentLength == 0)
                        {
                            bool invalidId = true;
                            int segmentCount = str.Length / segmentLength;

                            for (int segment = 1; invalidId && segment < segmentCount; segment++)
                            {
                                int offset = segment * segmentLength;

                                for (int idx = 0; idx < segmentLength; idx++)
                                {
                                    if (str[idx] != str[idx + offset])
                                    {
                                        invalidId = false;
                                        break;
                                    }
                                }
                            }

                            if (invalidId)
                            {
                                result += id;
                                break;
                            }
                        }
                    }
                }
            }

            Assert.Equal(31578210022, result);
        }
    }
}