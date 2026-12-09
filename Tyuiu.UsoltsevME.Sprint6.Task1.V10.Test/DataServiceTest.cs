
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.UsoltsevME.Sprint6.Task1.V10.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task1.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFunction()
        {
            DataService ds = new DataService();

            double[] wait = { 0.52, 4.00, -0.75 };

            double[] res = ds.GetMassFunction(-1, 1);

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
