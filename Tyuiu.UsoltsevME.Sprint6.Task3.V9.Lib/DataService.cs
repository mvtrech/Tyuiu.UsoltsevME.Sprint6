
using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UsoltsevME.Sprint6.Task3.V9.Lib
{
    public class DataService : ISprint6Task3V9
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] result = (int[,])matrix.Clone();

            int[] column = new int[5];

            for (int i = 0; i < 5; i++)
            {
                column[i] = result[i, 4];
            }

            Array.Sort(column);

            for (int i = 0; i < 5; i++)
            {
                result[i, 4] = column[i];
            }

            return result;
        }
    }
}
