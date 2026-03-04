using ConsoleApp2;
using System;
using лаба1;
using System;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
        
            // Создание массива точек для треугольника
            Point[] trianglePoints = new Point[]
            {
                new Point(0, 0),
                new Point(5, 0),
                new Point(2, 4)
            };

            // Создание объекта через конструктор с массивом
            VectorGraphic triangle = new VectorGraphic(
                "Треугольник",
                "Красный",
                "Черный",
                trianglePoints
            );

            // Вывод начальной информации
            triangle.DisplayInfo();

            // Добавление одной точки
            Console.WriteLine("\nДобавление точки");
            triangle.AddPoint(new Point(1, 1));

            // Добавление нескольких точек через массив
            Console.WriteLine("\nДобавление нескольких точек");
            Point[] newPoints = new Point[]
            {
                new Point(3, 3),
                new Point(4, 4),
                new Point(6, 6)
            };
            triangle.AddPoints(newPoints);

            triangle.DisplayInfo();

            // Удаление точки с использованием out
            Console.WriteLine("\nУдаление точки с out параметром");
            Point deletedPoint;
            if (triangle.RemovePoint(2, out deletedPoint))
            {
                Console.WriteLine($"Удаленная точка: ({deletedPoint.X}, {deletedPoint.Y})");
            }

            // Удаление точки по координатам
            Console.WriteLine("\nУдаление точки по координатам");
            triangle.RemovePointByCoordinates(4, 4);

            triangle.DisplayInfo();

            // Демонстрация увеличения массива
            Console.WriteLine("\nУвеличение размера массива");
            triangle.ResizeArray(20);

            // Добавляем еще точки
            triangle.AddPoint(new Point(10, 10));
            triangle.AddPoint(new Point(11, 11));

            triangle.DisplayInfo();

            // Создание второго графика с прямоугольником
            Console.WriteLine("\n Создание второго графика \n");

            Point[] rectanglePoints = new Point[]
            {
                new Point(0, 0),
                new Point(0, 4),
                new Point(6, 4),
                new Point(6, 0)
            };

            VectorGraphic rectangle = new VectorGraphic(
                "Прямоугольник",
                "Синий",
                "Зеленый",
                rectanglePoints
            );

            rectangle.DisplayInfo();

            // Демонстрация расчета площади с ref
            string calculationMethod = "";
            double area = rectangle.CalculateArea(ref calculationMethod);
            Console.WriteLine($"Площадь прямоугольника: {area:F2}");
            Console.WriteLine($"Метод расчета: {calculationMethod}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}