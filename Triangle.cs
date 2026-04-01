using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProjectOne
{
    public class Triangle : Figure, ICostable
    {
        public double A;
        public double B;
        public double C;

        public Triangle(double a, double b, double c)
        {
            if (a + b <= c || a + c <= b || b + c <= a)
                throw new Exception("Не треугольник");
            A = a; B = b; C = c;
            Name = "Треугольник";
            Color = "Зелёный";
        }
        public override double GetArea()
        {
            double p = (A + B + C) / 2;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }
        public override double GetPerimeter()
        {
            return A + B + C;
        }
        public override string GetInfo()
        {
            return base.GetInfo() + "стороны " + A + " " + B + " " + C + " площадь " + GetArea() + " периметр " + GetPerimeter();
        }
        public double CalculateMaterialCost(double price)
        {
            return GetArea() * price;
        }
    }
}