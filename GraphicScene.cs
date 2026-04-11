using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4
{
    /// ПАРАМЕТРИЧЕСКИЙ ПОЛИМОРФИЗМ / GENERICS (лекция 3, слайд 31-37)
    /// T - параметр типа, подставляется конкретный тип при создании
    /// where T : GraphicObject - ОГРАНИЧЕНИЕ (лекция 3, слайд 37)
    /// Зачем ограничение: чтобы компилятор знал, что у типа T есть методы
    /// Scale(), Draw(), ContainsPoint(). Без ограничения он не даст их вызывать.
    public class GraphicScene<T> where T : GraphicObject
    {
        // ПОЛЯ (хранят данные класса)

        /// <summary>
        /// List<T> - КОЛЛЕКЦИЯ (лекция 4, слайд 11-13)
        /// Динамический массив, который может увеличиваться и уменьшаться.
        /// Отличие от обычного массива: размер не фиксированный.
        /// Методы List: Add() - добавить, Remove() - удалить, Count - количество
        /// </summary>
        private List<T> objects = new List<T>();

        /// <summary>
        /// СТАТИЧЕСКОЕ ПОЛЕ (лекция 3, слайд 2-5)
        /// Принадлежит ТИПУ (классу), а не объекту.
        /// Существует в единственном экземпляре для всех сцен.
        /// Если создать 3 сцены, то totalCount будет один на всех.
        /// Доступ через имя класса: GraphicScene<T>.TotalObjectsCount
        /// </summary>
        private static int totalCount = 0;

        // СВОЙСТВА (обеспечивают контролируемый доступ к полям)

        /// <summary>
        /// Статическое свойство - доступ к totalCount извне (только чтение)
        /// static - значит принадлежит классу, а не объекту
        /// => - сокращённая запись геттера (return totalCount)
        /// </summary>
        public static int TotalObjectsCount => totalCount;

        /// <summary>
        /// Свойство только для чтения - количество объектов на этой сцене
        /// objects.Count - свойство списка, возвращает число элементов
        /// </summary>
        public int ObjectCount => objects.Count;

        // МЕТОДЫ (действия, которые может выполнять класс)

        /// <summary>
        /// Добавление объекта на сцену
        /// objects.Add() - метод списка, добавляет элемент в конец
        /// totalCount++ - увеличиваем общий счётчик (static)
        /// </summary>
        public void AddObject(T obj)
        {
            objects.Add(obj);
            totalCount++;
            Console.WriteLine($"Добавлен: {obj.Name}");
        }

        /// <summary>
        /// Удаление объекта со сцены
        /// objects.Remove() - метод списка, удаляет элемент
        /// Возвращает true, если элемент был найден и удалён
        /// </summary>
        public void RemoveObject(T obj)
        {
            if (objects.Remove(obj))
            {
                totalCount--;
                Console.WriteLine($"Удалён: {obj.Name}");
            }
        }

        /// <summary>
        /// ПЕРЕГРУЗКА ОПЕРАТОРА + (лекция 3, слайд 25-28)
        /// Позволяет писать: scene = scene + triangle
        /// Вместо: scene.AddObject(triangle)
        /// 
        /// Особенности перегрузки:
        /// - static - оператор принадлежит классу
        /// - operator - ключевое слово для перегрузки
        /// - + - какой оператор перегружаем
        /// - первый параметр - левый операнд (scene)
        /// - второй параметр - правый операнд (obj)
        /// 
        /// Бинарный оператор - работает с двумя операндами
        /// </summary>
        public static GraphicScene<T> operator +(GraphicScene<T> scene, T obj)
        {
            scene.AddObject(obj);  // просто вызываем существующий метод
            return scene;          // возвращаем сцену (для цепочек операций)
        }

        /// <summary>
        /// ПЕРЕГРУЗКА ОПЕРАТОРА - (лекция 3, слайд 25-28)
        /// Позволяет писать: scene = scene - photo
        /// Вместо: scene.RemoveObject(photo)
        /// 
        /// Должен быть перегружен, если перегружен + (хотя это не обязательно,
        /// но логично для симметрии)
        /// </summary>
        public static GraphicScene<T> operator -(GraphicScene<T> scene, T obj)
        {
            scene.RemoveObject(obj);
            return scene;
        }

        /// <summary>
        /// Масштабирование всех объектов на сцене
        /// foreach - оператор перебора коллекции (лекция 4, слайд 8-10)
        /// 
        /// Как работает foreach:
        /// 1. Берёт перечислитель (IEnumerator) у коллекции
        /// 2. Пока есть элементы, переходит к следующему
        /// 3. Для каждого элемента выполняет тело цикла
        /// 
        /// obj.Scale(factor) - ПОЛИМОРФНЫЙ ВЫЗОВ (позднее связывание)
        /// Компилятор не знает, какой именно Scale() вызовется:
        /// - VectorGraphic.Scale() - масштабирует точки
        /// - RasterImage.Scale() - масштабирует размеры
        /// Решение принимается во время выполнения программы
        /// </summary>
        public void ScaleAll(double factor)
        {
            foreach (var obj in objects)
                obj.Scale(factor);  // полиморфный вызов
            Console.WriteLine($"Масштабирование всех объектов (x{factor})");
        }

        /// <summary>
        /// Поиск объектов, содержащих заданную точку
        /// 
        /// LINQ (Language Integrated Query) - язык интегрированных запросов
        /// objects.Where(...) - фильтрует коллекцию
        /// obj.ContainsPoint(x, y) - условие отбора (предикат)
        /// .ToList() - преобразует результат в список
        /// 
        /// Лекция 4, слайд 31 - LINQ запросы
        /// </summary>
        public List<T> GetObjectsAt(int x, int y)
        {
            return objects.Where(obj => obj.ContainsPoint(x, y)).ToList();
        }

        /// <summary>
        /// Отрисовка всех объектов на сцене
        /// 
        /// foreach - перебираем каждый объект
        /// obj.Draw() - ПОЛИМОРФНЫЙ ВЫЗОВ
        /// Для VectorGraphic выведет: 📐 Треугольник [(100,150)] точек: 3
        /// Для RasterImage выведет: 🖼️ Фото [(300,200)] 640×480
        /// 
        /// Один и тот же код, разный результат - это и есть полиморфизм
        /// </summary>
        public void RenderAll()
        {
            Console.WriteLine($"\nСЦЕНА (объектов: {objects.Count})");
            foreach (var obj in objects)
                obj.Draw();  // полиморфный вызов
            Console.WriteLine();
        }
    }
}