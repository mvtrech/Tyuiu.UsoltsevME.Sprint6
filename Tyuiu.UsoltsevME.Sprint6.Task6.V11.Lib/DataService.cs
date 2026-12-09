
using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UsoltsevME.Sprint6.Task6.V11.Lib
{
    public class DataService : ISprint6Task6V11
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            string result = "";

            for (int i = 0; i < lines.Length; i++)
            {
                string[] words = lines[i].Split(
                    new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                if (words.Length >= 2)
                {
                    result += words[words.Length - 2];
                }

                if (i < lines.Length - 1)
                {
                    result += Environment.NewLine;
                }
            }

            return result;
        }
    }
}
