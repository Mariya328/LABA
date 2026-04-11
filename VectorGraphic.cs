using System;
using System.Collections.Generic;

namespace Lab4
{

    public class VectorGraphic : GraphicObject
    {

        private List<(double X, double Y)> points = new List<(double, double)>();

        public VectorGraphic(double x, double y, string name) : base(x, y, name) { }

        public void AddPoint(double x, double y) => points.Add((x, y));

        public override void Scale(double factor)
        {
            base.Scale(factor);

            for (int i = 0; i < points.Count; i++)
            {
                var p = points[i];
                double relX = p.X - X;
                double relY = p.Y - Y;
                points[i] = (X + relX * factor, Y + relY * factor);
            }
        }


        public static VectorGraphic operator *(VectorGraphic v, double factor)
        {
            var result = new VectorGraphic(v.X, v.Y, v.Name);
            foreach (var p in v.points)
                result.AddPoint(p.X, p.Y);
            result.Scale(factor);
            return result;
        }

        public override void Draw()
        {
            Console.WriteLine($"{Name} [({X:F1}, {Y:F1})] точек: {points.Count}");
        }
        public override bool ContainsPoint(int x, int y)
        {
            foreach (var p in points)
                if (Math.Abs(p.X - x) < 5 && Math.Abs(p.Y - y) < 5)
                    return true;
            return false;
        }
    }
}