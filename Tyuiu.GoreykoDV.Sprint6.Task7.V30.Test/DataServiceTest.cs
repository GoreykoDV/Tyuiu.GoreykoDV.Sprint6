using Tyuiu.GoreykoDV.Sprint6.Task7.V30.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task7.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string tempPath = "test_task7.csv";

            File.WriteAllLines(tempPath, new string[]
            {
                "0;19;5",
                "4;-8;-13",
                "7;8;-18"
            });

            int[,] res = ds.GetMatrix(tempPath);

            
            Assert.AreEqual(8, res[0, 0]);
            Assert.AreEqual(4, res[1, 0]);
            Assert.AreEqual(8, res[2, 0]);
            Assert.AreEqual(19, res[0, 1]);
            Assert.AreEqual(-8, res[1, 1]);

            File.Delete(tempPath);
        }
    }
}
