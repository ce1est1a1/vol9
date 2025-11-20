using vol9.Interfaces;

namespace vol9.Classes
{
    public class BigRace
    {
        private List<Team> teams;
        private List<IGame> games;

        public BigRace()
        {
            teams = new List<Team>();
            games = new List<IGame>();
        }

        public void AddTeam(Team team)
        {
            teams.Add(team);
        }

        public void AddGame(IGame game)
        {
            games.Add(game);
        }

        public void StartShow()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*************************************************");
            Console.WriteLine("*  ДОБРО ПОЖАЛОВАТЬ НА ШОУ 'БОЛЬШИЕ ГОНКИ'!     *");
            Console.WriteLine("*************************************************");
            Console.ResetColor();

            foreach (IGame game in games)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(">>> ОБЪЯВЛЯЕТСЯ ИГРА: " + game.Name.ToUpper() + " <<<");
                Console.ResetColor();

                game.Play(); // Запуск логики игры

                Console.WriteLine("...Идет напряженная борьба...");

                foreach (Team team in teams)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(" + Команда [" + team.Name + "] финишировала полным составом (" + team.PlayersCount + " человеков)!");
                    Console.ResetColor();
                }
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*************************************************");
            Console.WriteLine("*  ПОБЕДИЛА ДРУЖБА))) СПАСИБО ЗА ВНИМАНИЕ!          *");
            Console.WriteLine("*************************************************");
            Console.ResetColor();
        }
    }
}
