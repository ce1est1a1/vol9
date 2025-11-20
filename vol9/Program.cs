using vol9.Classes;
using vol9.Games;

namespace Big_Races
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем шоу
            BigRace show = new BigRace();

            // Добавляем команды
            show.AddTeam(new Team("BetBoom Team(RU)", 15));
            show.AddTeam(new Team("Team Falcons(UAE)", 15));
            show.AddTeam(new Team("Xtreme(CH)", 15));
            show.AddTeam(new Team("Team Yandex(KZ)", 15));

            // Добавляем программу игр
            show.AddGame(new Beach());
            show.AddGame(new MouseTrap());
            show.AddGame(new Sea());
            show.AddGame(new Fishing());
            show.AddGame(new Postmen());
            show.AddGame(new Slide());

            // Финалочка
            show.AddGame(new MyGame());

            // Поехали!
            show.StartShow();

            Console.ReadLine();
        }
    }
}
