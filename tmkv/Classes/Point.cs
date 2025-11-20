namespace tmkv.Classes
{
    public class Point : Figure
    {
        public Point(string color, bool isVisible) : base(color, isVisible)
        {
        }

        public override void DisplayInfo()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Тип: Точка. ");
            Console.ResetColor();
            base.DisplayInfo(); 
        }
    }
}
