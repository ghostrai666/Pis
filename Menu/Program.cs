using TestMenu;

namespace Menu
{
    class Program
    {
        static void Main()
        {
            Menu menu = new Menu();

            menu.Add(new ItemPlay("Запуск игры"));
            menu.Add(new ItemExit("Выход"));

            menu.Run();
        }
    }
}
