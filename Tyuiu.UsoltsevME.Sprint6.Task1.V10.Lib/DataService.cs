
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UsoltsevME.Sprint6.Task1.V10.Lib
{
    public class DataService : ISprint6Task1V10
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];

            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;

                double denominator = 3 * x + 0.5;

                if (denominator == 0)
                {
                    result[i] = 0;
                }
                else
                {
                    double y = Math.Sin(x)
                        + 2.0 / denominator
                        - 2 * Math.Cos(x) * 2 * x;

                    result[i] = Math.Round(y, 2);
                }
            }

            return result;
        }
    }
}
