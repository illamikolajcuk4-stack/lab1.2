using System;
namespace LabWork1_2
{
    public class Line
    {
        //інкапсуляція
        private double x1, y1;
        private double x2, y2;
        //Конструктор без параметрів
        public Line()
        {
            x1 = 0; y1 = 0;
            x2 = 1; y2 = 1;
        }
        //Конструктор з параметрами
        public Line(double x1, double y1, double x2, double y2)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        }
        //Конструктор копіювання
        public Line(Line other)
        {
            this.x1 = other.x1;
            this.y1 = other.y1;
            this.x2 = other.x2;
            this.y2 = other.y2;
        }
        //Деструктор
        ~Line()
        {

        }
        //Властивості тільки для читання 
        public double X1 => x1;
        public double Y1 => y1;
        public double X2 => x2;
        public double Y2 => y2;
        //Метод обчислення довжини
        public double GetLength()
        {
            return Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        }
        //Метод обчислення кута
        public double GetAngle()
        {
            double radians = Math.Atan2(y2 - y1, x2 - x1);
            return radians * (180 / Math.PI);
        }
    }
}