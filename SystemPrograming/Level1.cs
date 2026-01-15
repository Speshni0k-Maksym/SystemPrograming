using System;
using System.IO;

namespace SystemPrograming
{
    class Level1
    {
        public static void Task1()
        {
            Console.Write("Введіть ім'я: ");
            string name = Console.ReadLine();

            File.WriteAllText("greeting.txt", $"Привіт, {name}!");

            string content = File.ReadAllText("greeting.txt");
            Console.WriteLine("З файлу: " + content);
        }

        public static void Task2()
        {
            Console.Write("Введіть ім'я файлу: ");
            string filename = Console.ReadLine();

            if (File.Exists(filename))
            {
                string[] lines = File.ReadAllLines(filename);
                Console.WriteLine($"Кількість рядків: {lines.Length}");
            }
            else
            {
                Console.WriteLine("Файл не знайдено");
            }
        }
    }
}