
using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UsoltsevME.Sprint6.Task7.V16.Lib
{
    public class DataService : ISprint6Task7V16
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;

            char[] separators = { ',', ';', '\t', ' ' };

            string[] firstRow = lines[0].Split(
                separators,
                StringSplitOptions.RemoveEmptyEntries
            );

            int columns = firstRow.Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] numbers = lines[i].Split(
                    separators,
                    StringSplitOptions.RemoveEmptyEntries
                );

                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(numbers[j]);
                }
            }

            return matrix;
        }
    }
}
