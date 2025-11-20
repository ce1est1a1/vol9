namespace tmkv.Classes
{
    public class Rectangle : Point
    {
        public double Width;
        public double Height;

        public Rectangle(string color, bool isVisible, double width, double height) : base(color, isVisible)
        {
            Width = width;
            Height = height;
        }

        public double CalculateArea()
        {
            return Width * Height;
        }

        public override void DisplayInfo()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Тип: Прямоугольник. ");
            Console.ResetColor();
            Console.WriteLine("Цвет: " + Color + ". Размеры: " + Width + "x" + Height);
            Console.WriteLine("   >> Площадь: " + CalculateArea());
        }
    }
}
