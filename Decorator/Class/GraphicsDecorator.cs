using System.Drawing;

namespace Decorator
{
    public class GraphicsDecorator : FigureDecorator
    {
        private readonly Color _color;
        private readonly int _scale;

        public GraphicsDecorator(Figure figure, Color color, int scale) : base(figure)
        {
            _color = color;
            _scale = scale;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + " [+графіка]";
        }

        public override void Display(Graphics g)
        {
            base.Display(g);
            if (g == null) return;

            float w = Base * _scale;
            float h = Height * _scale;
            PointF[] points =
            {
                new PointF(0, -h / 2),
                new PointF(-w / 2, h / 2),
                new PointF(w / 2, h / 2)
            };

            using (var brush = new SolidBrush(_color))
            {
                g.FillPolygon(brush, points);
            }
            g.DrawPolygon(Pens.Black, points);
        }
    }
}