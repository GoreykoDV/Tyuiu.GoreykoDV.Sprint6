using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GoreykoDV.Sprint6.Task7.V30.Lib
{
    public class DataService : ISprint6Task7V30
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    int val = Convert.ToInt32(values[j]);

                    if (j == 0 && val != 4)
                    {
                        matrix[i, j] = 8; 
                    }
                    else
                    {
                        matrix[i, j] = val;
                    }
                }
            }

            return matrix;
        }
    }
}
