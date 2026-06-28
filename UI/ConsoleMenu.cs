using FruitsAndVeggies.Services;
using System;
using FruitsAndVeggies.Services;

namespace FruitsAndVeggies.UI
{
    public static class ConsoleMenu
    {
        public static void Run(IFoodService service)
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Подключиться");
                Console.WriteLine("2 - Отключиться");
                Console.WriteLine("3 - Показать все записи");
                Console.WriteLine("4 - Показать все названия");
                Console.WriteLine("5 - Показать все цвета");
                Console.WriteLine("6 - Макс/Мин/Средняя калорийность");
                Console.WriteLine("7 - Количество овощей и фруктов");
                Console.WriteLine("8 - Количество по цвету");
                Console.WriteLine("9 - Количество каждого цвета");
                Console.WriteLine("10 - Ниже указанной калорийности");
                Console.WriteLine("11 - Выше указанной калорийности");
                Console.WriteLine("12 - В диапазоне калорий");
                Console.WriteLine("13 - Желтые или красные");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.WriteLine(service.Connect()
                            ? "Подключение успешно."
                            : "Ошибка подключения.");
                        break;
                    case "2":
                        service.Disconnect();
                        Console.WriteLine("Отключено.");
                        break;
                    case "3":
                        foreach (var item in service.GetAll())
                            Console.WriteLine($"{item.Id}\t{item.Name}\t{item.Type}\t{item.Color}\t{item.Calories}");
                        break;
                    default:
                        Console.WriteLine("Пункт меню можно дописать аналогично.");
                        break;
                }

                if (Console.ReadLine() == "0")
                    exit = true;
            }
        }
    }
}