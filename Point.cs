using System;

namespace Lab2.Shapes
{
    public class Point
    {
        private double x;
        private double y;

        public double X
        {
            get { return x; }
            set { x = value; }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }

        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public void Scale(double factor)
        {
            x *= factor;
            y *= factor;
        }

        public override string ToString()
        {
            return $"({x:F2}, {y:F2})";
        }

        public double DistanceTo(Point other)
        {
            double dx = x - other.x;
            double dy = y - other.y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}