namespace Lab1._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите предложение:");
            string sentence = Console.ReadLine();
            int Chars = 0;
            int Count = 0;
            foreach (char c in sentence)
            {
                Chars++;

                if (char.IsLetter(c))
                {
                    Count++;
                }
            }

            if (Chars > 0)
            {
                double percentage = (double)Count / Chars * 100;
                Console.WriteLine($"\nВсего символов: {Chars}");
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