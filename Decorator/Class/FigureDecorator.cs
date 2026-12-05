using System.Drawing;

namespace Decorator
{
    public abstract class FigureDecorator : Figure
    {
        protected Figure figure;

        protected FigureDecorator(Figure figure)
        {
            this.figure = figure;
        }

        public override int Base
        {
            get { return figure.Base; }
        }

        public override int Height
        {
            get { return figure.Height; }
        }

        public override string GetInfo()
        {
            return figure.GetInfo();
        }

        public override void Display(Graphics g)
        {
            figure.Display(g);
        }
    }
}