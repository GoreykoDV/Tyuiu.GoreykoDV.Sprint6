using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GoreykoDV.Sprint6.Task4.V11.Lib
{
    public class DataService : ISprint6Task4V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 - 2 * x;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) + (Math.Sin(x) / denominator) - (4 * x);
                }

                valueArray[count] = Math.Round(y, 2);
                count++;
            }

            return valueArray;
        }
    }
}
