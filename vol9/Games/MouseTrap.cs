using vol9.Interfaces;

namespace vol9.Games
{
    public class MouseTrap : IGame
    {
        public string Name
        {
            get { return "Мышеловка"; }
        }

        public void Play()
        {
            Console.WriteLine("Инструктор: Пробегите через вращающиеся молоты и не попадитесь!");
        }
    }
}
