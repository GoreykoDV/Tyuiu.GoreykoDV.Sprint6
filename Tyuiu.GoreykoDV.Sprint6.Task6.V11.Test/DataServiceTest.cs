using Tyuiu.GoreykoDV.Sprint6.Task6.V11.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task6.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = "test_task6.txt";
            File.WriteAllLines(tempPath, new string[]
            {
                "MLgyapd btwMCZUcB dwCKLDzrngpZmJ",
                "kEPQzl NkEjxsqwKh PADUsjhlu JmSRt",
                "IOuDWll JmjQKHd gRwqYNbPcwgQilXS"
            });

            string res = ds.CollectTextFromFile(tempPath);

            string expected = "dwCKLDzrngpZmJ JmSRt gRwqYNbPcwgQilXS";

            Assert.AreEqual(expected, res);

            File.Delete(tempPath);
        }
    }
}
