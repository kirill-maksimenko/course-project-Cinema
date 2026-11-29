using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static System.Net.WebRequestMethods;

namespace Lab_6
{
    class Program
    {
        static void Main(string[] args)
        {
            Film[] films = new Film[100];
            int count = 3;
            films[0].Title = "Интерстеллар";
            films[0].Duration = 169;
            films[0].TicketPrice = 450;
            films[1].Title = "Начало";
            films[1].Duration = 148;
            films[1].TicketPrice = 400;
            films[2].Title = "Матрица";
            films[2].Duration = 136;
            films[2].TicketPrice = 350;
            string choice;
            do
            {
                Console.Clear();
                Console.WriteLine("=== КИНОТЕАТР ===");
                Console.WriteLine("1. Показать фильмы");
                Console.WriteLine("2. Добавить фильм");
                Console.WriteLine("3. Выход");
                Console.Write("Выберите действие: ");
                choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ShowFilms(films, count); break;

                    case "2":
                        AddFilm(films, ref count); break;

                    case "3":
                        Console.WriteLine("Выход из программы");
                        break;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            } 
            while (choice != "3");
        }
        static void ShowFilms(Film[] films, int count)
        {
            Console.Clear();
            Console.WriteLine("\n=== СПИСОК ФИЛЬМОВ ===");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("Название: " + films[i].Title);
                Console.WriteLine("Продолжительность: " + films[i].Duration + " мин.");
                Console.WriteLine("Цена билета: " + films[i].TicketPrice + " руб.");
                Console.WriteLine("------------------------");
            }
            string choice;
            do
            {
                Console.WriteLine("\n0. Вернуться в главное меню");
                Console.Write("Выберите действие: ");
                choice = Console.ReadLine();
                if (choice != "0")
                {
                    Console.WriteLine("Неверный выбор!");
                }
            } while (choice != "0");
        }
        static void AddFilm(Film[] films, ref int count)
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ ФИЛЬМА ===\n");
            int duration;
            double price;
            string title;
            if (count >= films.Length)
            {
                Console.WriteLine("Каталог фильмов заполнен!");
                Console.ReadKey();
                return;
            }
            Console.Write("Введите название фильма: ");
            title = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Ошибка! Название не может быть пустым.");
                Console.Write("Повторите ввод: ");
                title = Console.ReadLine();
            }
            Console.Write("Введите продолжительность фильма (мин): ");
            while (!int.TryParse(Console.ReadLine(), out duration) || duration <= 0)
            {
                Console.WriteLine("Ошибка! Введите положительное целое число.");
                Console.Write("Повторите ввод: ");
            }
            Console.Write("Введите цену билета: ");
            while (!double.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.WriteLine("Ошибка! Введите положительное число.");
                Console.Write("Повторите ввод: ");
            }
            films[count].Title = title;
            films[count].Duration = duration;
            films[count].TicketPrice = price;
            count++;
            Console.WriteLine("Фильм успешно добавлен!");
            string choice;
            do
            {
                Console.WriteLine("\n0. Вернуться в главное меню");
                Console.Write("Выберите действие: ");
                choice = Console.ReadLine();
                if (choice != "0")
                {
                    Console.WriteLine("Неверный выбор!");
                }
            } while (choice != "0");
        }
    }
    public struct Film
    {
        public string Title;
        public int Duration;
        public double TicketPrice;
    }
}