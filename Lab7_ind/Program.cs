using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Lab7_ind
{
    class Program
    {
        static void Main(string[] args)
        {
            Film[] films = new Film[3];
            films[0].Title = "Интерстеллар";
            films[0].Duration = 169;
            films[0].TicketPrice = 450;
            films[1].Title = "Начало";
            films[1].Duration = 148;
            films[1].TicketPrice = 400;
            films[2].Title = "Матрица";
            films[2].Duration = 136;
            films[2].TicketPrice = 350;
            foreach (Film film in films)
            {
                Console.WriteLine($"Название: {film.Title}");
                Console.WriteLine($"Длительность: {film.Duration} мин.");
                Console.WriteLine($"Цена билета: {film.TicketPrice} руб.");
                Console.WriteLine();
            }
        }
    }
    public struct Film
    {
        public string Title;
        public int Duration;
        public double TicketPrice;
    }
}