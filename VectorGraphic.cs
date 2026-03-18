using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Lab2.Abstract;
using Lab2.Shapes;

namespace Lab2.Shapes
{
    //инкапсуляция
    public class VectorGraphic : GraphicObject
    {
        // Приватные поля
        private List<Point> points;
        private bool isClosed;
        private double strokeWidth;

        // Публичные свойства
        public IReadOnlyList<Point> Points
        {
            get { return points.AsReadOnly(); }
        }

        public bool IsClosed
        {
            get { return isClosed; }
            set { isClosed = value; }
        }

        public double StrokeWidth
        {
            get { return strokeWidth; }
            set { strokeWidth = value > 0 ? value : 1; }
        }

        public int PointCount
        {
            get { return points.Count; }
        }

        // Конструкторы
        public VectorGraphic(double x, double y, string name = "VectorGraphic", string color = "Black")
            : base(x, y, name, color)
        {
            points = new List<Point>();
            isClosed = false;
            strokeWidth = 1.0;
        }

        public VectorGraphic(double x, double y, Point[] initialPoints, string name = "VectorGraphic", string color = "Black")
            : base(x, y, name, color)
        {
            points = new List<Point>(initialPoints);
            isClosed = false;
            strokeWidth = 1.0;
        }

        // Переопределение метода масштабирования
        public override void Scale(double factor)
        {
            // базовый метод для масштабирования 
            base.Scale(factor);

            Console.WriteLine($"ВЕКТОР Масштабирование всех точек с коэффициентом {factor:F2}");
            
            foreach (var point in points)
            {
                double relativeX = point.X - X;
                double relativeY = point.Y - Y;

                relativeX *= factor;
                relativeY *= factor;

                point.X = X + relativeX;
                point.Y = Y + relativeY;
            }

            Console.WriteLine($"  Все {points.Count} точек масштабированы");
        }


        public override void Draw()
        {
            Console.WriteLine($"\n ОТРИСОВКА ВЕКТОРНОГО ОБЪЕКТА: {Name}");
            Console.WriteLine($"  Позиция: ({X:F2}, {Y:F2})");
            Console.WriteLine($"  Цвет: {Color}");
            Console.WriteLine($"  Толщина линии: {strokeWidth}");
            Console.WriteLine($"  Замкнутый контур: {(isClosed ? "да" : "нет")}");
            Console.WriteLine($"  Количество точек: {points.Count}");

            if (points.Count > 0)
            {
                Console.WriteLine("  Точки контура:");
                for (int i = 0; i < points.Count; i++)
                {
                    Console.WriteLine($"    {i + 1}. {points[i]}");
                }


                double perimeter = CalculatePerimeter();
                Console.WriteLine($"  Периметр: {perimeter:F2}");

         

                if (isClosed && points.Count >= 3)
                {
                    double area = CalculateArea();
                    Console.WriteLine($"  Площадь: {area:F2}");
                }
            }
        }


        public override string GetInfo()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.GetInfo());
            sb.Append($", векторный объект, точек: {points.Count}, замкнут: {isClosed}");
            return sb.ToString();
        }

        public void AddPoint(Point point)
        {
            points.Add(point);
            Console.WriteLine($"Точка {point} добавлена в векторный объект '{Name}'");
        }

        public void AddPoint(double x, double y)
        {
            points.Add(new Point(x, y));
            Console.WriteLine($"Точка ({x:F2}, {y:F2}) добавлена в векторный объект '{Name}'");
        }

        public bool RemovePointAt(int index)
        {
            if (index >= 0 && index < points.Count)
            {
                Point removed = points[index];
                points.RemoveAt(index);
                Console.WriteLine($"Точка {removed} удалена из векторного объекта '{Name}'");
                return true;
            }
            return false;
        }

        public void ClearPoints()
        {
            points.Clear();
            Console.WriteLine($"Все точки удалены из векторного объекта '{Name}'");
        }

        public void CloseFigure()
        {
            isClosed = true;
            Console.WriteLine($"Фигура '{Name}' замкнута");
        }

        private double CalculatePerimeter()
        {
            if (points.Count < 2) return 0;

            double perimeter = 0;
            for (int i = 0; i < points.Count - 1; i++)
            {
                perimeter += points[i].DistanceTo(points[i + 1]);
            }


            if (isClosed && points.Count > 2)
            {
                perimeter += points[points.Count - 1].DistanceTo(points[0]);
            }

            return perimeter;
        }

        private double CalculateArea()
        {

            if (points.Count < 3 || !isClosed) return 0;

            double area = 0;
            for (int i = 0; i < points.Count; i++)
            {
                int j = (i + 1) % points.Count;
                area += points[i].X * points[j].Y;
                area -= points[j].X * points[i].Y;
            }

            return Math.Abs(area) / 2.0;
        }
    }
}