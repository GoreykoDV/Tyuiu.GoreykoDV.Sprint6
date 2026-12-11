using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GoreykoDV.Sprint6.Task5.V4.Lib
{
    public class DataService : ISprint6Task5V4
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> numbers = new List<double>();

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {                
                string cleanLine = line.Trim().Replace(',', '.');

                if (double.TryParse(cleanLine, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                {
                    if (value % 1 == 0)
                    {
                        numbers.Add(Math.Round(value, 3));
                    }
                }
            }

            return numbers.ToArray();
        }
    }
}
