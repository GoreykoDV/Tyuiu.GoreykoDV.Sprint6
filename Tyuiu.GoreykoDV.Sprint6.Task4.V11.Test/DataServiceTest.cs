using Tyuiu.GoreykoDV.Sprint6.Task4.V11.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task4.V11.Test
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
            Assert.AreEqual(1.0, res[5]); 
            Assert.AreEqual(0.0, res[6]); 
        }
    }
}
