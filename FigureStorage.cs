using System;

namespace ProjectOne
{
    public class FigureStorage
    {
        private Figure[] figures;
        private int count;

        public FigureStorage(int size)
        {
            figures = new Figure[size];
            count = 0;
        }
        public void AddFigure(Figure f)
        {
            if (count >= figures.Length)
            {
                Console.WriteLine("Места нет");
                return;
            }
            figures[count] = f;
            count++;
        }
        public Figure[] GetAll()
        {
            Figure[] result = new Figure[count];
            for (int i = 0; i < count; i++)
                result[i] = figures[i];
            return result;
        }
        public double GetTotalArea()
        {
            double total = 0;
            for (int i = 0; i < count; i++)
                total += figures[i].GetArea();
            return total;
        }
    }
}