using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GoreykoDV.Sprint6.Task3.V29.Lib
{
    public class DataService : ISprint6Task3V29
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = (int[,])matrix.Clone();
                        
            int colIndex = 4;

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    if (result[j, colIndex] > result[j + 1, colIndex])
                    {
                        int temp = result[j, colIndex];
                        result[j, colIndex] = result[j + 1, colIndex];
                        result[j + 1, colIndex] = temp;
                    }
                }
            }

            return result;
        }
    }
}
