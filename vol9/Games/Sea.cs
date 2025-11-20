using vol9.Interfaces;

namespace vol9.Games
{
    public class Sea : IGame
    {
        public string Name
        {
            get { return "Море"; }
        }

        public void Play()
        {
            Console.WriteLine("Инструктор: Плывите против течения! Берегитесь акул (надувных)!");
        }
    }
}
