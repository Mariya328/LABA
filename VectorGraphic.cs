using System;
using System.Collections.Generic;

namespace Lab3
{
    public class VectorGraphic : GraphicObject
    {
        private List<(double X, double Y)> points = new List<(double, double)>();

        public VectorGraphic(double x, double y, string name) : base(x, y, name) { }

        public void AddPoint(double x, double y)
        {
            points.Add((x, y));
        }

        public override void Scale(double factor)
        {
            base.Scale(factor);

            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i];

                double relX = point.X - X;
                double relY = point.Y - Y;

                relX *= factor;
                relY *= factor;

                points[i] = (X + relX, Y + relY);
            }
        }

        public override void Draw()
        {
            Console.WriteLine($"{Name} [({X:F1}, {Y:F1})] точек: {points.Count}");
        }

        public override bool ContainsPoint(int x, int y)
        {
            foreach (var p in points)
            {
                if (Math.Abs(p.X - x) < 5 && Math.Abs(p.Y - y) < 5)
                    return true;
            }
            return false;
        }
    }
}