using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GoreykoDV.Sprint6.Task6.V11.Lib
{
    public class DataService : ISprint6Task6V11
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string result = "";

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] words = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                                
                if (words.Length >= 2)
                {                    
                    result += words[words.Length - 2] + " ";
                }
                else if (words.Length == 1)
                {
                    result += words[0] + " ";
                }
            }

            return result.Trim();
        }
    }
}
