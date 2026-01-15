using System;
using System.IO;
using System.Linq;

namespace SystemPrograming
{
    class Level3
    {
        public static void Task5()
        {
            using (StreamWriter writer = new StreamWriter("log.txt", true))
            {
                string timestamp = DateTime.Now.ToString("[dd.MM.yyyy HH:mm]");
                writer.WriteLine($"{timestamp} Програму запущено");
            }

            Console.WriteLine("Запис додано до log.txt");
        }

        public static void Task6()
        {
            if (!File.Exists("sentences.txt"))
            {
                string[] sample = {
                    "Перше речення для прикладу.",
                    "Друге речення, трохи довше.",
                    "Третє!",
                    "Четверте речення має кілька слів для підрахунку."
                };
                File.WriteAllLines("sentences.txt", sample);
                Console.WriteLine("Створено sentences.txt з тестовими даними");
            }

            string[] lines = File.ReadAllLines("sentences.txt");
            var results = lines
                .Select((line, index) => $"Рядок {index + 1}: {line.Split(new char[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length} слів")
                .ToArray();

            File.WriteAllLines("analysis.txt", results);

            Console.WriteLine("Результати записано в analysis.txt:");
            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
        }
    }
}