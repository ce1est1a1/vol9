using vol9.Interfaces;

namespace vol9.Games
{
    public class MyGame : IGame
    {
        public string Name
        {
            get { return "Ивент 'Терновый Трон'"; }
        }

        public void Play()
        {
            Console.WriteLine("Судья: Ваша задача - дойти до лвл 7 тернового трона полным составом");
        }
    }
}
