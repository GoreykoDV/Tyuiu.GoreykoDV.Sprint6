using Tyuiu.GoreykoDV.Sprint6.Task3.V29.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task3.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[,]
            {
                { -2, -13, -15, -9, -17 },
                { 3, -20, -15, 27, 18 },
                { -12, -1, -20, 13, 0 },
                { 15, 32, 18, -12, -18 },
                { 16, 5, 3, -5, -8 }
            };

            int[,] expected = new int[,]
            {
                { -2, -13, -15, -9, -18 },
                { 3, -20, -15, 27, -17 },
                { -12, -1, -20, 13, -8 },
                { 15, 32, 18, -12, 0 },
                { 16, 5, 3, -5, 18 }
            };

            int[,] res = ds.Calculate(matrix);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Assert.AreEqual(expected[i, j], res[i, j]);
                }
            }
        }
    }
}
