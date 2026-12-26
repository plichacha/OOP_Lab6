using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace VirtualItemShop
{
    internal class Program
    {
        private static readonly ItemCollection shop = new ItemCollection();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1": AddItem(); break;
                    case "2": ViewAll(); break;
                    case "3": FindItem(); break;
                    case "4": DemonstrateBehavior(); break;
                    case "5": RemoveItem(); break;
                    case "6": StaticMethods(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Невідомий пункт меню."); break;
                }
                Console.WriteLine();
            }
            Console.WriteLine("Вихід із програми.");
        }

        static void PrintMenu()
        {
            Console.WriteLine("=== Магазин віртуальних предметів (Lab-6, List<T>) ===");
            Console.WriteLine("1 - Додати об'єкт");
            Console.WriteLine("2 - Переглянути всі об'єкти");
            Console.WriteLine("3 - Знайти об'єкт за назвою");
            Console.WriteLine("4 - Продемонструвати поведінку (Use/Repair/Enchant)");
            Console.WriteLine("5 - Видалити об'єкт");
            Console.WriteLine("6 - Статичні методи (CreatedCount, Currency, MoreValuable)");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        // --- Пункти меню (введення/виведення тут; бізнес-логіка — у ItemCollection) ---

        static void AddItem()
        {
            try
            {
                Console.Write("Назва: ");
                string name = Console.ReadLine();
                Console.Write("Рідкісність (COMMON/UNCOMMON/RARE/EPIC/LEGENDARY/MYTHIC): ");
                if (!Enum.TryParse(Console.ReadLine(), true, out ItemRarity rarity))
                    throw new ArgumentException("Error: invalid rarity!");
                Console.Write("Ціна: ");
                double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.Write("Міцність (0..100): ");
                int dur = int.Parse(Console.ReadLine());
                Console.Write("Можна торгувати (yes/no): ");
                bool tradable = Console.ReadLine()?.Trim().ToLower() == "yes";

                var item = new VirtualItem(name, rarity, price, dur, tradable);
                shop.Add(item);
                Console.WriteLine("Додано: " + item.Summary);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void ViewAll()
        {
            if (shop.Count == 0) { Console.WriteLine("Колекція порожня."); return; }
            Console.WriteLine($"Усього об'єктів: {shop.Count}");
            for (int i = 0; i < shop.Count; i++)
                Console.WriteLine($"  [{i}] {shop[i].Summary}");
        }

        static void FindItem()
        {
            Console.Write("Назва для пошуку: ");
            string name = Console.ReadLine();
            var found = shop.FindByName(name);
            Console.WriteLine(found != null ? "Знайдено: " + found.Summary : "Не знайдено.");
        }

        static void DemonstrateBehavior()
        {
            if (shop.Count == 0) { Console.WriteLine("Колекція порожня."); return; }
            var item = shop[0];
            Console.WriteLine("Об'єкт [0]: " + item.Summary);
            Console.WriteLine("Use(): " + item.Use() + " -> " + item.Summary);
            Console.WriteLine("Repair(): " + item.Repair() + " -> " + item.Summary);
            Console.WriteLine("Enchant(): " + item.Enchant() + " -> " + item.Summary);
        }

        static void RemoveItem()
        {
            Console.Write("Індекс об'єкта для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && shop.RemoveAt(idx))
                Console.WriteLine("Видалено. Залишилось: " + shop.Count);
            else
                Console.WriteLine("Невірний індекс.");
        }

        static void StaticMethods()
        {
            Console.WriteLine("CreatedCount = " + VirtualItem.CreatedCount);
            Console.WriteLine("Currency = " + VirtualItem.Currency);
            if (shop.Count >= 2)
            {
                var more = VirtualItem.MoreValuable(shop[0], shop[1]);
                Console.WriteLine("MoreValuable([0],[1]) = " + more.Summary);
            }
        }
    }
}
