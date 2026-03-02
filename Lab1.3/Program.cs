namespace Lab1._3
{
    public class Logic
    {
        public static int CountLetters(string sentence)
        {
            int count = 0;
            foreach (char c in sentence)
            {
                if (char.IsLetter(c))
                {
                    count++;
                }
            }
            return count;
        }

        public static double GetLetterPercentage(string sentence, int Count)
        {
            return sentence.Length > 0 ? (double)Count / sentence.Length * 100 : 0;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите предложение:");
            string sentence = Console.ReadLine();

            int Count = Logic.CountLetters(sentence);
            double percentage = Logic.GetLetterPercentage(sentence, Count);

            if (sentence.Length > 0)
            {
                Console.WriteLine($"\nВсего символов: {sentence.Length}");
                Console.WriteLine($"Букв: {Count}");
                Console.WriteLine($"Доля букв: {percentage:F2}%");
            }
            else
            {
                Console.WriteLine("Предложение пустое");
            }
        }
    }
}