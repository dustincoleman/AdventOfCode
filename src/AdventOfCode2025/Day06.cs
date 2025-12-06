
namespace AdventOfCode2025
{
    public class Day06
    {
        [Fact]
        public void Part1()
        {
            string[] lines = File.ReadAllLines("Day06.txt");
            List<MathProblem> list = new List<MathProblem>();

            foreach (string cell in lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                MathProblem mp = new MathProblem();
                mp.Numbers.Add(int.Parse(cell));
                list.Add(mp);
            }

            for (int i = 1; i < lines.Length - 1; i++)
            {
                string[] row = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < row.Length; j++)
                {
                    list[j].Numbers.Add(int.Parse(row[j]));
                }
            }

            string[] lastRow = lines[lines.Length - 1].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < lastRow.Length; i++)
            {
                list[i].Operator = lastRow[i][0];
            }

            long result = Sum(list);

            Assert.Equal(5316572080628, result);
        }

        [Fact]
        public void Part2()
        {
            long result = 0;
            Grid2<char> puzzle = PuzzleFile.ReadAsGrid("Day06.txt");

            char op = default;
            long temp = 0;

            foreach (Grid2Column<char> column in puzzle.Columns)
            {
                if (column[column.Count - 1] != ' ')
                {
                    op = column[column.Count - 1];
                    result += temp;
                    temp = (op == '*') ? 1 : 0;
                }

                string value = new string(column.Take(column.Count - 1).ToArray());

                if (!string.IsNullOrWhiteSpace(value))
                {
                    if (op == '*')
                    {
                        temp *= int.Parse(value);
                    }
                    else
                    {
                        temp += int.Parse(value);
                    }
                }
            }

            result += temp;

            Assert.Equal(11299263623062, result);
        }

        private long Sum(List<MathProblem> list)
        {
            long result = 0;

            foreach (MathProblem mp in list)
            {
                if (mp.Operator == '+')
                {
                    foreach (int num in mp.Numbers)
                    {
                        result += num;
                    }
                }
                else if (mp.Operator == '*')
                {
                    long temp = 1;

                    foreach (int num in mp.Numbers)
                    {
                        temp *= num;
                    }

                    result += temp;
                }
                else
                {
                    throw new Exception();
                }
            }

            return result;
        }

        private class MathProblem
        {
            internal List<int> Numbers = new List<int>();
            internal char Operator;
        }
    }
}