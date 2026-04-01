using System;
using System.Drawing;

namespace ProjectOne
{
    internal class Program
    {
        static void Main()
        {
            FigureStorage storage = new FigureStorage(10);
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n1.Добавить 2.Показать 3.Сравнить 4.Стоимость 5.Выход");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    AddFigure(storage);
                }
                else if (choice == "2")
                {
                    ShowAll(storage);
                }
                else if (choice == "3")
                {
                    Compare(storage);
                }
                else if (choice == "4")
                {
                    Cost(storage);
                }
                else if (choice == "5")
                {
                    exit = true;
                    break;
                }


            }

            static void AddFigure(FigureStorage storage)
            {
                Console.WriteLine("1 Круг, 2 Прямоугольник, 3 Треугольник");
                string type = Console.ReadLine();
                try
                {
                    Figure f = null;
                    if (type == "1")
                    {
                        Console.Write("Радиус: ");
                        double r = double.Parse(Console.ReadLine());
                        f = new Circle(r);
                    }
                    else if (type == "2")
                    {
                        Console.Write("Ширина: ");
                        double w = double.Parse(Console.ReadLine());
                        Console.Write("Высота: ");
                        double h = double.Parse(Console.ReadLine());
                        f = new Rectangle(w, h);
                    }
                    else if (type == "3")
                    {
                        Console.Write("Сторона a: ");
                        double a = double.Parse(Console.ReadLine());
                        Console.Write("Сторона b: ");
                        double b = double.Parse(Console.ReadLine());
                        Console.Write("Сторона c: ");
                        double c = double.Parse(Console.ReadLine());
                        f = new Triangle(a, b, c);
                    }
                    else
                    {
                        Console.WriteLine("Неверно");
                        return;
                    }
                    storage.AddFigure(f);
                    Console.WriteLine("Добавлено");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }

            static void ShowAll(FigureStorage storage)
            {
                Figure[] figs = storage.GetAll();
                if (figs.Length == 0) Console.WriteLine("Нет фигур");
                else
                    for (int i = 0; i < figs.Length; i++)
                        Console.WriteLine((i + 1) + ". " + figs[i].GetInfo());
            }

            static void Compare(FigureStorage storage)
            {
                Figure[] figs = storage.GetAll();
                if (figs.Length < 2) { Console.WriteLine("Нужно минимум 2"); return; }
                Console.Write("Номер 1: ");
                int i1 = int.Parse(Console.ReadLine()) - 1;
                Console.Write("Номер 2: ");
                int i2 = int.Parse(Console.ReadLine()) - 1;
                if (i1 < 0 || i1 >= figs.Length || i2 < 0 || i2 >= figs.Length)
                {
                    Console.WriteLine("Неверный номер");
                    return;
                }
                Figure a = figs[i1];
                Figure b = figs[i2];
                if (a > b) Console.WriteLine(a.Name + " больше " + b.Name);
                else if (a < b) Console.WriteLine(a.Name + " меньше " + b.Name);
                else Console.WriteLine("Площади равны");
            }

            static void Cost(FigureStorage storage)
            {
                Figure[] figs = storage.GetAll();
                if (figs.Length == 0) { Console.WriteLine("Нет фигур"); return; }
                Console.Write("Цена за кв.м: ");
                double price = double.Parse(Console.ReadLine());
                foreach (Figure f in figs)
                {
                    double cost = ((ICostable)f).CalculateMaterialCost(price);
                    Console.WriteLine(f.Name + ": " + cost + " руб.");
                }
            }
        }
    }
}


