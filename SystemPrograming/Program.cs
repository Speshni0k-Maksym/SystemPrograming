using System;

namespace SystemPrograming
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Виберіть завдання:");
            Console.WriteLine("1 - Базове робота з файлами");
            Console.WriteLine("2 - Лічильник рядків");
            Console.WriteLine("3 - Фільтр помилок");
            Console.WriteLine("4 - Копіювання з нумерацією");
            Console.WriteLine("5 - Журнал подій");
            Console.WriteLine("6 - Аналітика речень");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": Level1.Task1(); break;
                case "2": Level1.Task2(); break;
                case "3": Level2.Task3(); break;
                case "4": Level2.Task4(); break;
                case "5": Level3.Task5(); break;
                case "6": Level3.Task6(); break;
                default: Console.WriteLine("Невірний вибір"); break;
            }
        }
    }
}