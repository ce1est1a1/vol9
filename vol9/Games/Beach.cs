using vol9.Interfaces;

namespace vol9.Games
{
    public class Beach : IGame
    {
        public string Name
        {
            get { return "Пляж"; }
        }

        public void Play()
        {
            Console.WriteLine("Инструктор: Надеть ласты! Бежать по горячему песку к морю!");
        }
    }
}
