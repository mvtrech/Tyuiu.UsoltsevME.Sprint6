
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UsoltsevME.Sprint6.Task4.V3.Lib
{
    public class DataService : ISprint6Task4V3
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];

            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;

                double denominator = Math.Sin(x) - 3 + x;

                if (Math.Abs(denominator) < 0.000000001)
                {
                    result[i] = 0;
                }
                else
                {
                    double y = (3 * x - 1.5) / denominator + 2;
                    result[i] = Math.Round(y, 2);
                }
            }

            return result;
        }
    }
}
