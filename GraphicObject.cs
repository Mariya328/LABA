using System;

namespace Lab2.Abstract
{
    public abstract class GraphicObject
    {
        // Приватные поля
        private double x;
        private double y;
        private string name;
        private string color;

        // Публичные свойства с аксессорами
        public double X
        {
            get { return x; }
            protected set { x = value; }
        }

        public double Y
        {
            get { return y; }
            protected set { y = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Color
        {
            get { return color; }
            set { color = value; }
        }

        // Конструктор
        protected GraphicObject(double x, double y, string name = "GraphicObject", string color = "Black")
        {
            this.x = x;
            this.y = y;
            this.name = name;
            this.color = color;
        }

        // Виртуальный метод для масштабирования
        public virtual void Scale(double factor)
        {
            if (factor <= 0)
            {
                throw new ArgumentException("Коэффициент масштабирования должен быть положительным");
            }

            x *= factor;
            y *= factor;

            Console.WriteLine($"[БАЗОВЫЙ КЛАСС] Масштабирование позиции объекта '{name}' с коэффициентом {factor:F2}");
            Console.WriteLine($"  Новая позиция: ({x:F2}, {y:F2})");
        }

        // Абстрактный метод 
        public abstract void Draw();

        // Виртуальный метод для получения информации
        public virtual string GetInfo()
        {
            return $"Объект: {name}, позиция: ({x:F2}, {y:F2}), цвет: {color}";
        }

        // Метод для перемещения
        public void Move(double dx, double dy)
        {
            x += dx;
            y += dy;
            Console.WriteLine($"Объект '{name}' перемещен на ({dx:F2}, {dy:F2}). Новая позиция: ({x:F2}, {y:F2})");
        }
    }
}