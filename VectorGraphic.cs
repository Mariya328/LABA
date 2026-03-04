using System;
using System.Collections.Generic;
using System.Text;

namespace лаба1
{

    internal class VectorGraphic
    {
        // Приватные поля
        private string name;
        private Point[] points;
        private string fillColor;
        private string outlineColor;
        private int pointCount;

        // Свойства
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Point[] Points
        {
            get { return points; }
            set { points = value; }
        }

        public string FillColor
        {
            get { return fillColor; }
            set { fillColor = value; }
        }

        public string OutlineColor
        {
            get { return outlineColor; }
            set { outlineColor = value; }
        }

        // Конструктор
        public VectorGraphic(string name, string fillColor, string outlineColor, int maxPoints = 100)
        {
            this.name = name;
            this.points = new Point[maxPoints];
            this.fillColor = fillColor;
            this.outlineColor = outlineColor;
            this.pointCount = 0;
        }

        // Конструктор с начальными точками
        public VectorGraphic(string name, string fillColor, string outlineColor, Point[] initialPoints)
        {
            this.name = name;
            this.points = new Point[initialPoints.Length];
            this.fillColor = fillColor;
            this.outlineColor = outlineColor;


            this.pointCount = initialPoints.Length;
            for (int i = 0; i < initialPoints.Length; i++)
            {
                this.points[i] = initialPoints[i];
            }
        }

        // Метод добавления одной точки
        // сигнатура 1 addpoint(point)
        public void AddPoint(Point point)
        {

            if (pointCount >= points.Length)
            {
                Console.WriteLine("Ошибка: достигнут максимальный размер массива!");
                return;
            }

            points[pointCount] = point;
            pointCount++;

            Console.WriteLine($"Точка ({point.X}, {point.Y}) добавлена в график '{name}'");
        }

        // Метод добавления нескольких точек
        //сигнатура 2 AddPoints(Point[])
        public void AddPoints(Point[] newPoints)
        {

            if (pointCount + newPoints.Length > points.Length)
            {
                Console.WriteLine("Ошибка: недостаточно места в массиве!");
                return;
            }

            for (int i = 0; i < newPoints.Length; i++)
            {
                points[pointCount] = newPoints[i];
                pointCount++;
            }

            Console.WriteLine($"Добавлено {newPoints.Length} точек в график '{name}'");
        }

        // Метод удаления точки по индексу
        // Сигнатура 3: RemovePoint(int, out Point)
        public bool RemovePoint(int index, out Point removedPoint)
        {
            removedPoint = null;

            if (index < 0 || index >= pointCount)
            {
                Console.WriteLine($"Ошибка: точка с индексом {index} не найдена");
                return false;
            }
            removedPoint = points[index];


            for (int i = index; i < pointCount - 1; i++)
            {
                points[i] = points[i + 1];
            }


            points[pointCount - 1] = null;
            pointCount--;

            Console.WriteLine($"Точка ({removedPoint.X}, {removedPoint.Y}) удалена из графика '{name}'");
            return true;
        }

        // Метод удаления точки по координатам сигнатура 4
        public bool RemovePointByCoordinates(int x, int y)
        {

            int indexToRemove = -1;
            for (int i = 0; i < pointCount; i++)
            {
                if (points[i].X == x && points[i].Y == y)
                {
                    indexToRemove = i;
                    break;
                }
            }

            if (indexToRemove == -1)
            {
                Console.WriteLine($"Ошибка: точка ({x}, {y}) не найдена");
                return false;
            }


            Point removed;
            return RemovePoint(indexToRemove, out removed);
        }

        // Метод расчета площади
        public double CalculateArea(ref string calculationMethod)
        {
            if (pointCount < 3)
            {
                Console.WriteLine("Недостаточно точек для расчета площади (минимум 3)");
                return 0;
            }

            double area = 0;
            int j = pointCount - 1;

            for (int i = 0; i < pointCount; i++)
            {
                area += (points[j].X + points[i].X) * (points[j].Y - points[i].Y);
                j = i;
            }

            area = Math.Abs(area / 2.0);
            calculationMethod = "Формула Гаусса (метод трапеций)";

            return area;
        }


        public void DisplayInfo()
        {
            Console.WriteLine($"\nИнформация о графике '{name}'");
            Console.WriteLine($"Цвет заливки: {fillColor}");
            Console.WriteLine($"Цвет контура: {outlineColor}");
            Console.WriteLine($"Количество точек: {pointCount}/{points.Length} (заполнено/всего)");

            if (pointCount > 0)
            {
                Console.WriteLine("Список точек:");
                for (int i = 0; i < pointCount; i++)
                {
                    Console.WriteLine($"  {i + 1}. ({points[i].X}, {points[i].Y})");
                }

                string method = "";
                double area = CalculateArea(ref method);
                if (area > 0)
                {
                    Console.WriteLine($"Площадь фигуры: {area:F2} (метод: {method})");
                }
            }
            else
            {
                Console.WriteLine("Точек пока нет");
            }

        }


        public void ResizeArray(int newSize)
        {
            if (newSize <= points.Length)
            {
                Console.WriteLine("Новый размер должен быть больше текущего");
                return;
            }

            Point[] newArray = new Point[newSize];
            for (int i = 0; i < pointCount; i++)
            {
                newArray[i] = points[i];
            }

            points = newArray;
            Console.WriteLine($"Размер массива увеличен до {newSize}");
        }
    }

    // Класс Point
    public class Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}