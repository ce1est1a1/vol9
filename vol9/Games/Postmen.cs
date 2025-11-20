using vol9.Interfaces;

namespace vol9.Games
{
    public class Postmen : IGame
    {
        public string Name
        {
            get { return "Почтальоны"; }
        }

        public void Play()
        {
            Console.WriteLine("Инструктор: Доставьте письма, перепрыгивая через барьеры!");
        }
    }
}
