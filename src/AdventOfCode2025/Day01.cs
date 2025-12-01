namespace AdventOfCode2025
{
    public class Day01
    {
        [Fact]
        public void Part1()
        {
            int pos = 50;
            int result = 0;

            foreach (string line in File.ReadAllLines("Day01.txt"))
            {
                int count = int.Parse(line.Substring(1));

                if (line[0] == 'L')
                {
                    pos += count;
                }
                else if (line[0] == 'R')
                {
                    pos -= count;
                }
                else
                {
                    throw new Exception("Unexpected input");
                }

                if (pos % 100 == 0)
                {
                    result++;
                }
            }

            Assert.Equal(1097, result);
        }

        [Fact]
        public void Part2()
        {
            int pos = 50;
            int result = 0;

            foreach (string line in File.ReadAllLines("Day01.txt"))
            {
                int count = int.Parse(line.Substring(1));

                if (line[0] == 'L')
                {
                    for (int i = 0; i < count; i++)
                    {
                        pos++;

                        if (pos % 100 == 0)
                        {
                            result++;
                        }
                    }
                }
                else if (line[0] == 'R')
                {
                    for (int i = 0; i < count; i++)
                    {
                        pos--;

                        if (pos % 100 == 0)
                        {
                            result++;
                        }
                    }
                }
                else
                {
                    throw new Exception("Unexpected input");
                }

                
            }

            Assert.Equal(7101, result);
        }
    }
}