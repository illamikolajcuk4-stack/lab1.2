using System;
namespace LabWork1_2
{
    class Program
    {
        static void Main(string[] args)
        {
            //для коректного відображення кирилиці
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота 1.2: Відрізки");
            //створення об'єкта через введення даних
            Console.WriteLine("\nВведіть координати для першого відрізка:");
            Console.Write("x1: "); double ux1 = double.Parse(Console.ReadLine());
            Console.Write("y1: "); double uy1 = double.Parse(Console.ReadLine());
            Console.Write("x2: "); double ux2 = double.Parse(Console.ReadLine());
            Console.Write("y2: "); double uy2 = double.Parse(Console.ReadLine());
            Line userLine = new Line(ux1, uy1, ux2, uy2);
            //створення об'єкта конструктором за замовчуванням
            Line defaultLine = new Line();
            //створення копії конструктор копіювання
            Line copyLine = new Line(userLine);
            //виведення результатів
            DisplayLineInfo("Ваш відрізок", userLine);
            DisplayLineInfo("Дефолтний відрізок", defaultLine);
            DisplayLineInfo("Копія вашого відрізка", copyLine);
            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
        //окремий метод для виведення даних об'єкта
        static void DisplayLineInfo(string label, Line line)
        {
            Console.WriteLine($"\n--- {label} ---");
            Console.WriteLine($"Координати: ({line.X1}, {line.Y1}) - ({line.X2}, {line.Y2})");
            Console.WriteLine($"Довжина: {line.GetLength():F2}");
            Console.WriteLine($"Кут з OX: {line.GetAngle():F2}°");
        }
    }
}