using System;

namespace Lab4
{

    public class RasterImage : GraphicObject
    {
        public int Width { get; private set; }
        public int Height { get; private set; }

        public RasterImage(double x, double y, int w, int h, string name) : base(x, y, name)
        {
            Width = w;
            Height = h;
        }

        public override void Scale(double factor)
        {
            base.Scale(factor);
            Width = (int)(Width * factor);
            Height = (int)(Height * factor);
        }

        public override void Draw()
        {
            Console.WriteLine($"{Name} [({X:F1}, {Y:F1})] {Width}×{Height}");
        }

        public override bool ContainsPoint(int x, int y)
        {
            return x >= X && x <= X + Width && y >= Y && y <= Y + Height;
        }
    }
}