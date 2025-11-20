using tmkv.Classes;
using tmkv.Interfaces;

namespace tmkv
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- ЧАСТЬ 1 ---
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("=== ЗАДАНИЕ 1: ШИФРОВАЛЬНАЯ МАШИНА ===");
            Console.ResetColor();
            Console.WriteLine();

            ICipher cipherA = new ACipher();
            string textA = "Hello";
            Console.WriteLine("ACipher (Сдвиг): " + textA + " -> " + cipherA.Encode(textA));

            Console.WriteLine();

            ICipher cipherB = new BCipher();
            string textB = "ПРИВЕТ";
            Console.WriteLine("BCipher (Замена): " + textB + " -> " + cipherB.Encode(textB));

            // --- ЧАСТЬ 2 ---
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("=== ЗАДАНИЕ 2: ГЕОМЕТРИЧЕСКИЕ ФИГУРЫ ===");
            Console.ResetColor();
            Console.WriteLine();

            Point p = new Point("Красный", true);
            p.DisplayInfo();
            p.MoveHorizontal(10);

            Console.WriteLine("-------------------------");

            Circle c = new Circle("Зеленый", false, 5.5);
            c.DisplayInfo();
            c.ChangeColor("Оранжевый");
            c.DisplayInfo();

            Console.WriteLine("-------------------------");

            Rectangle r = new Rectangle("Синий", true, 10, 20);
            r.DisplayInfo();
            r.MoveVertical(50);

            Console.ReadLine();
        }
    }
}
