using System;

namespace Lab4
{
    public abstract class GraphicObject
    {
        public double X { get; protected set; }
        public double Y { get; protected set; }
        public string Name { get; set; }

        protected GraphicObject(double x, double y, string name)
        {
            X = x;
            Y = y;
            Name = name;
        }

        public virtual void Scale(double factor)
        {
            X *= factor;
            Y *= factor;
        }

        public abstract void Draw();
        public abstract bool ContainsPoint(int x, int y);

        // НОВЫЙ МЕТОД ДЛЯ ПЕРЕМЕЩЕНИЯ
        public void MoveTo(int newX, int newY)
        {
            X = newX;
            Y = newY;
            Console.WriteLine($"📍 {Name}: перемещён в ({newX}, {newY})");
        }

        public static bool operator ==(GraphicObject a, GraphicObject b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return a.X == b.X && a.Y == b.Y;
        }

        public static bool operator !=(GraphicObject a, GraphicObject b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is GraphicObject other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return X.GetHashCode() ^ Y.GetHashCode();
        }
    }
}