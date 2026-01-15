using System;
using System.IO;
using System.Linq;

namespace SystemPrograming
{
    class Level2
    {
        public static void Task3()
        {
            Console.Write("Введіть ім'я файлу: ");
            string filename = Console.ReadLine();

            if (File.Exists(filename))
            {
                var errorLines = File.ReadAllLines(filename)
                    .Where(line => line.ToLower().Contains("error"))
                    .ToArray();

                File.WriteAllLines("errors.txt", errorLines);
                Console.WriteLine($"Знайдено {errorLines.Length} рядків з помилками");
            }
            else
            {
                Console.WriteLine("Файл не знайдено");
            }
        }

        public static void Task4()
        {
            if (!File.Exists("input.txt"))
            {
                File.WriteAllText("input.txt", "Перший рядок\nДругий рядок\nТретій рядок");
                Console.WriteLine("Створено input.txt з тестовими даними");
            }

            string[] lines = File.ReadAllLines("input.txt");

            var numberedLines = lines
                .Select((line, index) => $"{index + 1}: {line}")
                .ToArray();

            File.WriteAllLines("output.txt", numberedLines);
            Console.WriteLine("Файл output.txt створено");
        }
    }
}