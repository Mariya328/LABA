using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4
{

    public class GraphicScene<T> where T : GraphicObject
    {

        private List<T> objects = new List<T>();

        private static int totalCount = 0;

        public static int TotalObjectsCount => totalCount;
        public int ObjectCount => objects.Count;

        public void AddObject(T obj)
        {
            objects.Add(obj);
            totalCount++;
            Console.WriteLine($"Добавлен: {obj.Name}");
        }

        public void RemoveObject(T obj)
        {
            if (objects.Remove(obj))
            {
                totalCount--;
                Console.WriteLine($"Удалён: {obj.Name}");
            }
        }

        public static GraphicScene<T> operator +(GraphicScene<T> scene, T obj)
        {
            scene.AddObject(obj);
            return scene;
        }

        public static GraphicScene<T> operator -(GraphicScene<T> scene, T obj)
        {
            scene.RemoveObject(obj);
            return scene;
        }

        public void ScaleAll(double factor)
        {
            foreach (var obj in objects)
                obj.Scale(factor); 
            Console.WriteLine($"Масштабирование всех объектов (x{factor})");
        }

        public List<T> GetObjectsAt(int x, int y)
        {
            return objects.Where(obj => obj.ContainsPoint(x, y)).ToList();
        }

        public void RenderAll()
        {
            Console.WriteLine($"\nСЦЕНА (объектов: {objects.Count})");
            foreach (var obj in objects)
                obj.Draw(); 
            Console.WriteLine();
        }
    }
}