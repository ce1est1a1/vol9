using vol9.Interfaces;

namespace vol9.Games
{
    public class Slide : IGame
    {
        public string Name
        {
            get { return "Горка"; }
        }

        public void Play()
        {
            Console.WriteLine("Инструктор: Взбирайтесь на скользкую гору, помогая товарищам!");
        }
    }
}
