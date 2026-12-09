
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UsoltsevME.Sprint6.Task5.V25.Lib
{
    public class DataService : ISprint6Task5V25
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            MatchCollection matches = Regex.Matches(
                text,
                @"[-+]?\d+(?:[.,]\d+)?(?:[eE][-+]?\d+)?"
            );

            List<double> result = new List<double>();

            foreach (Match match in matches)
            {
                string number = match.Value.Replace(',', '.');

                double value;

                if (double.TryParse(
                    number,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value))
                {
                    if (value != 0)
                    {
                        result.Add(Math.Round(value, 3));
                    }
                }
            }

            return result.ToArray();
        }
    }
}
