namespace Menu
{
    /// <summary>Консольное меню.</summary>
    public class Menu
    {
        /// <summary>Пункты меню.</summary>
        private List<MenuItem> items = new List<MenuItem>();

        /// <summary>Добавляет пункт в меню.</summary>
        public void Add(MenuItem item)
        {
            items.Add(item);
        }

        /// <summary>Показывает меню в цикле и выполняет выбранный пункт.</summary>
        public void Run()
        {
            while (true)
            {
                ClearScreen();
                Console.WriteLine("пункты меню");

                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine((i + 1) + " - " + items[i].Title);
                }

                Console.WriteLine();
                Console.Write("Выберите пункт: ");

                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("Некорректный ввод");
                    Console.ReadKey();
                    continue;
                }

                if (number >= 1 && number <= items.Count)
                {
                    items[number - 1].Execute();
                }
                else
                {
                    Console.WriteLine("Нет такого пункта.");
                }

                Console.WriteLine();
                Console.WriteLine("----");
                Console.ReadKey();
            }
        }

        /// <summary>Очищает экран без падения при перенаправленном выводе.</summary>
        private static void ClearScreen()
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
            }
        }
    }
}
