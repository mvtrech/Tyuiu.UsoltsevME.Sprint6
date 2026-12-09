
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UsoltsevME.Sprint6.Task2.V24.Lib
{
    public class DataService : ISprint6Task2V24
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];

            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;

                double denominator = 2 - x;

                if (denominator == 0)
                {
                    result[i] = 0;
                }
                else
                {
                    double y = Math.Sin(x)
                        + (Math.Cos(x) + 1) / denominator
                        + 2 * x;

                    result[i] = Math.Round(y, 2);
                }
            }

            return result;
        }
    }
}
