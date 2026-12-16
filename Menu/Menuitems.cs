using igra;

namespace TestMenu
{
    // запуск игры
    public class ItemPlay : MenuItem
    {
        public ItemPlay(string name)
        {
            Title = name;
        }

        public override void Execute()
        {
            Game game = new Game();

            game.Run();

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
            Console.ReadKey();
        }
    }

    // выход из программы
    public class ItemExit : MenuItem
    {
        public ItemExit(string name)
        {
            Title = name;
        }

        public override void Execute()
        {
            Environment.Exit(0);
        }
    }
}
