using System;

namespace Lab3
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ №3 - ВАРИАНТ 15");

            var scene = new GraphicScene<GraphicObject>();

            var triangle = new VectorGraphic(100, 150, "Треугольник");
            triangle.AddPoint(150, 100);  
            triangle.AddPoint(200, 150);  
            triangle.AddPoint(100, 200);  

            var photo = new RasterImage(300, 200, 640, 480, "Фото пейзажа");

            var square = new VectorGraphic(500, 300, "Квадрат");
            square.AddPoint(500, 300); 
            square.AddPoint(600, 300); 
            square.AddPoint(600, 400);  
            square.AddPoint(500, 400);  

            var icon = new RasterImage(700, 500, 64, 64, "Иконка");

            Console.WriteLine("ДОБАВЛЕНИЕ ОБЪЕКТОВ");
            scene.AddObject(triangle);
            scene.AddObject(photo);
            scene.AddObject(square);
            scene.AddObject(icon);

            Console.WriteLine($"\n ВСЕГО ОБЪЕКТОВ: {GraphicScene<GraphicObject>.TotalObjectsCount}");

            scene.RenderAll();

            Console.WriteLine("МАСШТАБИРОВАНИЕ x1.5");
            scene.ScaleAll(1.5);
            scene.RenderAll();

            Console.WriteLine("МАСШТАБИРОВАНИЕ x0.5");
            scene.ScaleAll(0.5);
            scene.RenderAll();

            Console.WriteLine("ПОИСК ОБЪЕКТОВ");

            Console.WriteLine("\n Поиск в точке (150, 150):");
            var found1 = scene.GetObjectsAt(150, 150);
            foreach (var obj in found1)
                Console.WriteLine($"  • {obj.Name}");

            Console.WriteLine("\n Поиск в точке (300, 200):");
            var found2 = scene.GetObjectsAt(300, 200);
            foreach (var obj in found2)
                Console.WriteLine($"   {obj.Name}");

            Console.WriteLine("\n Поиск в точке (999, 999):");
            var found3 = scene.GetObjectsAt(999, 999);
            foreach (var obj in found3)
                Console.WriteLine($"   {obj.Name}");
            if (found3.Count == 0)
                Console.WriteLine("   (нет объектов)");

            Console.WriteLine($"\n ФИНАЛЬНАЯ СТАТИСТИКА:");
            Console.WriteLine($"  Объектов на сцене: {scene.ObjectCount}");
            Console.WriteLine($"  Всего объектов: {GraphicScene<GraphicObject>.TotalObjectsCount}");

            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА ВЫПОЛНЕНА!");
        }
    }
}