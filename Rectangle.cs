using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOne
{
    public class Rectangle : Figure, ICostable
    {
        public double Width;
        public double Height;

        public Rectangle(double w, double h)
        {
            if (w <= 0 || h <= 0) throw new Exception("Стороны > 0");
            Width = w;
            Height = h;
            Name = "Прямоугольник";
            Color = "Синий";
        }
        public override double GetArea()
        {
            return Width * Height;
        }
        public override double GetPerimeter()
        {
            return 2 * (Width + Height);
        }
        public override string GetInfo()
        {
            return base.GetInfo() + "ширина " + Width + " высота " + Height + " площадь " + GetArea() + " периметр " + GetPerimeter();
        }
        public double CalculateMaterialCost(double price)
        {
            return GetArea() * price;
        }
    }
}
