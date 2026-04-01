using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace ProjectOne
{
    public abstract class Figure
    {
        public string Name;
        public string Color;

        public abstract double GetArea();
        public abstract double GetPerimeter();
        public virtual string GetInfo()
        {
            return Name + " (" + Color + ")";
        }

        //операторы сравнения по площади
        public static bool operator >(Figure a, Figure b)
        {
            return a.GetArea() > b.GetArea();
        }
        public static bool operator <(Figure a, Figure b)
        {
            return a.GetArea() < b.GetArea();
        }
        public static bool operator ==(Figure a, Figure b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            return Math.Abs(a.GetArea() - b.GetArea()) < 0.01;
        }
        public static bool operator !=(Figure a, Figure b)
        {
            return !(a == b);
        }

        //оператор + складывает периметры
        public static double operator +(Figure a, Figure b)
        {
            return a.GetPerimeter() + b.GetPerimeter();
        }
    }
}