namespace Menu
{
    public class Menu
    {
        private List<MenuItem> items = new List<MenuItem>();

        public void Add(MenuItem item)
        {
            items.Add(item);
        }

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

        // очистка экрана не должна ронять программу, если вывод перенаправлен в файл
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
