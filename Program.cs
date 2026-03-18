using System;
using System.Collections.Generic;
using Lab2.Abstract;
using Lab2.Shapes;
using Lab2.Enums;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("            ЛАБОРАТОРНАЯ РАБОТА №2 - ВАРИАНТ 17");
            Console.WriteLine("    GraphicObject (X,Y) + VectorGraphic и RasterImage");

            //  ЧАСТЬ 1: ДЕМОНСТРАЦИЯ ИНКАПСУЛЯЦИИ 
            Console.WriteLine(" ЧАСТЬ 1: ДЕМОНСТРАЦИЯ ИНКАПСУЛЯЦИИ");

            // Создание векторного объекта с инкапсулированными полями
            VectorGraphic vector = new VectorGraphic(100, 150, "Мой вектор", "Blue");

            // Доступ через свойства (get/set)
            Console.WriteLine($"Создан векторный объект:");
            Console.WriteLine($"  Имя: {vector.Name} (get)");
            Console.WriteLine($"  Позиция: X={vector.X}, Y={vector.Y} (get)");
            Console.WriteLine($"  Цвет: {vector.Color} (get)");

            // Изменение через свойства (set)
            vector.Name = "Звезда";
            vector.Color = "Red";
            vector.StrokeWidth = 2.5;
            vector.IsClosed = true;

            Console.WriteLine($"\nПосле изменения свойств:");
            Console.WriteLine($"  Имя: {vector.Name}");
            Console.WriteLine($"  Цвет: {vector.Color}");
            Console.WriteLine($"  Толщина линии: {vector.StrokeWidth}");
            Console.WriteLine($"  Замкнут: {vector.IsClosed}");

            //  ЧАСТЬ 2: ДЕМОНСТРАЦИЯ ПОЛИМОРФИЗМА 
            Console.WriteLine("\n🔹 ЧАСТЬ 2: ДЕМОНСТРАЦИЯ ПОЛИМОРФИЗМА");

            // Создаем список объектов базового типа
            List<GraphicObject> objects = new List<GraphicObject>();

            // Создаем векторные объекты
            VectorGraphic triangle = new VectorGraphic(200, 200, "Треугольник", "Green");
            triangle.AddPoint(250, 150);  
            triangle.AddPoint(300, 250);  
            triangle.AddPoint(200, 250);  
            triangle.CloseFigure();
            objects.Add(triangle);

            VectorGraphic line = new VectorGraphic(50, 300, "Линия", "Black");
            line.AddPoint(100, 350);
            line.AddPoint(200, 400);
            objects.Add(line);

            // Создаем растровые объекты
            RasterImage photo = new RasterImage(400, 150, 1920, 1080, "photos/landscape.jpg",
                                                "Фото пейзажа", "TrueColor");
            photo.BitDepth = 32;
            photo.DPI = 300;
            photo.Interpolation = InterpolationMode.Bicubic;
            objects.Add(photo);

            RasterImage icon = new RasterImage(600, 300, 64, 64, "icons/app.png",
                                               "Иконка приложения", "RGBA");
            icon.BitDepth = 24;
            objects.Add(icon);

            // Демонстрация полиморфизма - вызываем Draw() для всех объектов
            Console.WriteLine("\n ПОЛИМОРФНЫЙ ВЫЗОВ МЕТОДА Draw():");
            foreach (var obj in objects)
            {
                obj.Draw();
            }

            // ЧАСТЬ 3: ДЕМОНСТРАЦИЯ ВИРТУАЛЬНОГО МЕТОДА SCALE 
            Console.WriteLine("\n ЧАСТЬ 3: ДЕМОНСТРАЦИЯ ВИРТУАЛЬНОГО МЕТОДА Scale()");

            Console.WriteLine("\n МАСШТАБИРОВАНИЕ ВЕКТОРНОГО ОБЪЕКТА (коэффициент 1.5):");
            triangle.Scale(1.5);

            Console.WriteLine("\n МАСШТАБИРОВАНИЕ ВЕКТОРНОГО ОБЪЕКТА (коэффициент 0.5):");
            line.Scale(0.5);

            Console.WriteLine("\n МАСШТАБИРОВАНИЕ РАСТРОВОГО ОБЪЕКТА (увеличение 2.0):");
            photo.Scale(2.0);

            Console.WriteLine("\n МАСШТАБИРОВАНИЕ РАСТРОВОГО ОБЪЕКТА (уменьшение 0.3):");
            icon.Scale(0.3);

            // ЧАСТЬ 4: ДЕМОНСТРАЦИЯ РАЗЛИЧНЫХ МЕТОДОВ ИНТЕРПОЛЯЦИИ
            Console.WriteLine("\n ЧАСТЬ 4: ВЛИЯНИЕ МЕТОДОВ ИНТЕРПОЛЯЦИИ НА КАЧЕСТВО");

            RasterImage testImage = new RasterImage(700, 400, 100, 100, "test.png", "Тестовое изображение");

            // Тестируем разные методы интерполяции
            InterpolationMode[] modes = {
                InterpolationMode.NearestNeighbor,
                InterpolationMode.Bilinear,
                InterpolationMode.Bicubic,
                InterpolationMode.Lanczos
            };

            foreach (var mode in modes)
            {
                testImage.Interpolation = mode;
                Console.WriteLine($"\nМетод интерполяции: {mode}");
                testImage.Scale(3.0);
            }

            // ЧАСТЬ 5: ДЕМОНСТРАЦИЯ МОДИФИКАТОРОВ ДОСТУПА
            Console.WriteLine("\n ЧАСТЬ 5: ДЕМОНСТРАЦИЯ МОДИФИКАТОРОВ ДОСТУПА");

            Console.WriteLine("public: доступны везде (Name, Color, X, Y, Draw(), Scale())");
            Console.WriteLine("protected: доступны в классе и наследниках (поля x, y в GraphicObject)");
            Console.WriteLine("private: доступны только внутри класса (points в VectorGraphic)");

           
            Console.WriteLine($"\n  Чтение координат через public свойства: X={triangle.X}, Y={triangle.Y}");

           
            Console.WriteLine($"  Доступ к точкам только через Points (IReadOnlyList): {triangle.PointCount} точек");

            // ЧАСТЬ 6: ДЕМОНСТРАЦИЯ ПОТЕРИ КАЧЕСТВА
            Console.WriteLine("\n ЧАСТЬ 6: ДЕМОНСТРАЦИЯ ПОТЕРИ КАЧЕСТВА ПРИ МАСШТАБИРОВАНИИ");

            RasterImage qualityDemo = new RasterImage(100, 100, 500, 500, "quality.jpg", "Демо качества");
            qualityDemo.Interpolation = InterpolationMode.Bilinear;

            Console.WriteLine("\nМногократное масштабирование (накопление потерь качества):");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\n Шаг {i + 1} ");
                qualityDemo.Scale(0.7);  // уменьшаем
                qualityDemo.Scale(1.5);  // увеличиваем обратно
            }

            //  ЧАСТЬ 7: ДОПОЛНИТЕЛЬНЫЕ МЕТОДЫ 
            Console.WriteLine("\n ЧАСТЬ 7: ДОПОЛНИТЕЛЬНЫЕ МЕТОДЫ КЛАССОВ");


            Console.WriteLine("\n Работа с векторным объектом:");
            triangle.Move(50, 30);
            triangle.AddPoint(280, 180);
            triangle.RemovePointAt(1);

            Console.WriteLine("\n Работа с растровым объектом:");
            photo.ChangeResolution(1280, 720);
            photo.SetInterpolationMode(InterpolationMode.Lanczos);
            photo.SaveAs("photos/landscape_compressed.jpg");

            Console.WriteLine("                     ИТОГОВАЯ ОТРИСОВКА");


            foreach (var obj in objects)
            {
                obj.Draw();
                Console.WriteLine();
            }


            Console.WriteLine("              ПРОВЕРКА ТРЕБОВАНИЙ ЛАБОРАТОРНОЙ");


            Console.WriteLine("Иерархия классов (3 класса):");
            Console.WriteLine("GraphicObject (базовый абстрактный класс)");
            Console.WriteLine("VectorGraphic (производный класс)");
            Console.WriteLine("RasterImage (производный класс)");

            Console.WriteLine("\n Инкапсуляция данных:");
            Console.WriteLine("private поля: x, y, points, width, height и др.");
            Console.WriteLine("public свойства с get/set для доступа");

            Console.WriteLine("\n Модификаторы доступа:");
            Console.WriteLine("public: методы Draw(), Scale(), свойства Name, Color");
            Console.WriteLine("protected: поля x, y в базовом классе");
            Console.WriteLine("private: points в VectorGraphic, width/height в RasterImage");

            Console.WriteLine("\n Полиморфизм:");
            Console.WriteLine("virtual Scale() в базовом классе");
            Console.WriteLine("override Scale() в наследниках");
            Console.WriteLine("abstract Draw() в базовом классе");

            Console.WriteLine("\n Массив базового типа:");
            Console.WriteLine("List<GraphicObject> содержит разные типы объектов");
            Console.WriteLine("Полиморфный вызов Draw() и Scale()");


            Console.WriteLine("              ЛАБОРАТОРНАЯ РАБОТА ВЫПОЛНЕНА УСПЕШНО!");

            Console.WriteLine("Нажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}