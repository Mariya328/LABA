using Lab4;
using System;

namespace Lab4
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ №4\n");

            var triangle = new VectorGraphic(100, 150, "Треугольник");
            triangle.AddPoint(150, 100);
            triangle.AddPoint(200, 150);
            triangle.AddPoint(100, 200);

            var photo = new RasterImage(300, 200, 640, 480, "Фото");

            var square = new VectorGraphic(500, 300, "Квадрат");
            square.AddPoint(500, 300);
            square.AddPoint(600, 300);
            square.AddPoint(600, 400);
            square.AddPoint(500, 400);

            var scene = new GraphicScene<GraphicObject>();

            Console.WriteLine("ПЕРЕГРУЗКА + (добавление)");
            scene = scene + triangle;
            scene = scene + photo;
            scene = scene + square;

            Console.WriteLine($"\nВсего объектов: {GraphicScene<GraphicObject>.TotalObjectsCount}");

            Console.WriteLine("\nМЕТОД РАСШИРЕНИЯ MoveTo");
            triangle.MoveTo(200, 250); 
            square.MoveTo(100, 100);   

            Console.WriteLine("\nПЕРЕГРУЗКА * (масштабирование вектора)");
            Console.WriteLine($"Было: X={triangle.X}, Y={triangle.Y}");
            var scaledTriangle = triangle * 2.0;
            Console.WriteLine($"Стало (новая копия): X={scaledTriangle.X}, Y={scaledTriangle.Y}");

            Console.WriteLine("\nПЕРЕГРУЗКА == (сравнение)");
            var triangle2 = new VectorGraphic(100, 150, "Треугольник2");
            triangle2.AddPoint(150, 100);
            triangle2.AddPoint(200, 150);
            triangle2.AddPoint(100, 200);
            Console.WriteLine($"triangle == triangle2: {triangle == triangle2}");
            Console.WriteLine($"triangle == square: {triangle == square}");

            Console.WriteLine("\nПЕРЕГРУЗКА - (удаление)");
            scene = scene - photo;

            Console.WriteLine("\nФИНАЛЬНАЯ СЦЕНА");
            scene.RenderAll();

        }
    }


    public static class GraphicObjectExtensions
    {

        public static void MoveTo(this GraphicObject obj, int newX, int newY)
        {
            obj.MoveTo(newX, newY);  
        }
    }
}