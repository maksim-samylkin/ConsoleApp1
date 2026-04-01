using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProjectOne
{
    public class Circle : Figure, ICostable
    {
        public double Radius;

        public Circle(double radius)
        {
            if (radius <= 0) throw new Exception("Радиус > 0");
            Radius = radius;
            Name = "Круг";
            Color = "Белый";
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
        public override double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }
        public override string GetInfo()
        {
            return base.GetInfo() + "радиус " + Radius + " площадь " + GetArea() + " периметр " + GetPerimeter();
        }
        public double CalculateMaterialCost(double price)
        {
            return GetArea() * price;
        }
    }
}