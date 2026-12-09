
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.UsoltsevME.Sprint6.Task2.V24.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task2.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFunction()
        {
            DataService ds = new DataService();

            double[] wait =
            {
                -8.86, -7.19, -6.14, -4.76, -2.33,
                1.00, 4.38, 0.00, 6.13, 7.07, 8.61
            };

            double[] res = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidRange()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, res.Length);
        }
    }
}
