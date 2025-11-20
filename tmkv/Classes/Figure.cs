namespace tmkv.Classes
{
    public abstract class Figure
    {
        public string Color;
        public bool IsVisible;

        public Figure(string color, bool isVisible)
        {
            Color = color;
            IsVisible = isVisible;
        }

        public virtual void MoveHorizontal(int distance)
        {
            Console.WriteLine("-> Сдвиг по горизонтали: " + distance);
        }

        public virtual void MoveVertical(int distance)
        {
            Console.WriteLine("| Сдвиг по вертикали: " + distance);
        }

        public void ChangeColor(string newColor)
        {
            Console.ForegroundColor = ConsoleColor.Yellow; 
            Console.WriteLine("Кисть маляра меняет цвет с " + Color + " на " + newColor);
            Console.ResetColor();
            Color = newColor;
        }

        public virtual void DisplayInfo()
        {
            string state = string.Empty;
            if (IsVisible)
            {
                state = "Видима";
            }
            else
            {
                state = "Скрыта (Невидима)";
            }

            Console.WriteLine("Фигура: [Цвет: " + Color + "] [Статус: " + state + "]");
        }
    }
}
