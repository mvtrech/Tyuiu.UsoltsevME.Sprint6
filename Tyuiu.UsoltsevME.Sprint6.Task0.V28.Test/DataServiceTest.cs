
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.UsoltsevME.Sprint6.Task0.V28.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task0.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();

            double result = ds.Calculate(3);

            Assert.AreEqual(169.890, result, 0.001);
        }

        [TestMethod]
        public void CalculateZeroTest()
        {
            DataService ds = new DataService();

            double result = ds.Calculate(0);

            Assert.AreEqual(0.0, result, 0.001);
        }

        [TestMethod]
        public void CalculateNegativeTest()
        {
            DataService ds = new DataService();

            double result = ds.Calculate(-2);

            Assert.AreEqual(-49.960, result, 0.001);
        }
    }
}
