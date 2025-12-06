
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
            Grid2<char> puzzle = PuzzleFile.ReadAsGrid("Day06.txt");
            List<MathProblem> list = new List<MathProblem>();
            MathProblem? current = null;

            foreach (Grid2Column<char> column in puzzle.Columns)
            {
                char op = column[column.Count - 1];

                if (op != ' ')
                {
                    current = new MathProblem();
                    current.Operator = op;
                }

                int value = 0;

                for (int i = 0; i < column.Count - 1; i++)
                {
                    if (column[i] != ' ')
                    {
                        value *= 10;
                        value += int.Parse(column[i].ToString());
                    }
                }

                if (value > 0)
                {
                    current!.Numbers.Add(value);
                }
                else
                {
                    list.Add(current!);
                    current = null;
                }
            }

            list.Add(current!);
            current = null;

            long result = Sum(list);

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