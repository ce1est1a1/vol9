using vol9.Interfaces;

namespace vol9.Games
{
    public class Fishing : IGame
    {
        public string Name
        {
            get { return "Рыбалка"; }
        }

        public void Play()
        {
            Console.WriteLine("Инструктор: Ловите рыбу удочкой, стоя на качающейся платформе!");
        }
    }
}
