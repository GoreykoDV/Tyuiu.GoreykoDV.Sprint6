using Tyuiu.GoreykoDV.Sprint6.Task5.V4.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task5.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = "test_input.txt";
            File.WriteAllLines(tempPath, new string[] { "-1", "2,5", "3", "-1", "-2,6", "-3", "0", "5,7" });

            double[] res = ds.LoadFromDataFile(tempPath);
            double[] expected = { -1, 3, -1, -3, 0 };

            CollectionAssert.AreEqual(expected, res);

            File.Delete(tempPath);
        }
    }
}
