using System;
using System.Drawing;

namespace Decorator
{
    public class ConsoleDecorator : FigureDecorator
    {
        public ConsoleDecorator(Figure figure) : base(figure)
        {
        }

        public override string GetInfo()
        {
            return base.GetInfo() + " [+консоль]";
        }

        public override void Display(Graphics g)
        {
            base.Display(g);
            PrintToConsole();
        }

        private void PrintToConsole()
        {
            Console.WriteLine(figure.GetInfo());

            int rows = Height;
            int b = Base;
            for (int i = 1; i <= rows; i++)
            {
                int width = Math.Max(1, (int)Math.Round((double)b * i / rows));
                int pad = (b - width) / 2;
                Console.WriteLine(new string(' ', pad) + new string('*', width));
            }
            Console.WriteLine();
        }
    }
}