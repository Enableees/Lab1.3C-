using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1._3
{
    public class Logic
    {
        public static string GetLetterPercentage(string sentence)
        {
            if (string.IsNullOrEmpty(sentence))
            {
                return "Предложение пустое";
            }

            int letterCount = 0;
            foreach (char c in sentence)
            {
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
            }

            double percentage = (double)letterCount / sentence.Length * 100;

            return $"Всего символов: {sentence.Length}\nБукв: {letterCount}\nДоля букв: {percentage.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}%";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите предложение:");
            string sentence = Console.ReadLine();

            string result = Logic.GetLetterPercentage(sentence);
            Console.WriteLine(result);
        }
    }
}