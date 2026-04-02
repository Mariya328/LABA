using System;

namespace Lab3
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
    }
}