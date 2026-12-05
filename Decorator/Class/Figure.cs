using System.Drawing;

namespace Decorator
{
    public abstract class Figure
    {
        public abstract int Base { get; }
        public abstract int Height { get; }
        public abstract string GetInfo();
        public abstract void Display(Graphics g);
    }
}