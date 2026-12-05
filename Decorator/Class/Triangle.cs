using System.Drawing;

namespace Decorator
{
    public class Triangle : Figure
    {
        private readonly int _base;
        private readonly int _height;

        public Triangle(int baseLength, int height)
        {
            _base = baseLength;
            _height = height;
        }

        public override int Base
        {
            get { return _base; }
        }

        public override int Height
        {
            get { return _height; }
        }

        public override string GetInfo()
        {
            double area = _base * _height / 2.0;
            return string.Format("Трикутник: основа {0}, висота {1}, площа {2:F1}",
                _base, _height, area);
        }

        public override void Display(Graphics g)
        {

        }
    }
}