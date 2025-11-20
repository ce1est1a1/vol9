namespace tmkv.Classes
{
    public class Circle : Point
    {
        public double Radius;

        public Circle(string color, bool isVisible, double radius) : base(color, isVisible)
        {
            Radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override void DisplayInfo()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Тип: Окружность. ");
            Console.ResetColor();
            // Используем base, но добавляем свои данные
            Console.WriteLine("Цвет: " + Color + ". Радиус: " + Radius);
            Console.WriteLine("   >> Площадь: " + CalculateArea());
        }
    }
}
