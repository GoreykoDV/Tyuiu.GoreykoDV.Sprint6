using Tyuiu.GoreykoDV.Sprint6.Task2.V25.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task2.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);

            Assert.AreEqual(11, res.Length);
            Assert.AreEqual(0.75, res[5]);
        }
    }
}
