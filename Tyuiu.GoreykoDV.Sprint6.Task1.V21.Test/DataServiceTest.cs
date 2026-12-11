using Tyuiu.GoreykoDV.Sprint6.Task1.V21.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task1.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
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
