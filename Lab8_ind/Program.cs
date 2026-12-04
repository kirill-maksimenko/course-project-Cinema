using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Lab8_ind
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Movie> movies = new List<Movie>();
            movies.Add(new Movie { Title = "Интерстеллар", Director = "Кристофер Нолан", ReleaseYear = 2014, Rating = 8.7, Duration = 169 });
            movies.Add(new Movie { Title = "Начало", Director = "Кристофер Нолан", ReleaseYear = 2010, Rating = 8.8, Duration = 148 });
            movies.Add(new Movie { Title = "Тёмный рыцарь", Director = "Кристофер Нолан", ReleaseYear = 2008, Rating = 9.0, Duration = 152 });
            movies.Add(new Movie { Title = "Титаник", Director = "Джеймс Кэмерон", ReleaseYear = 1997, Rating = 7.9, Duration = 194 });
            movies.Add(new Movie { Title = "Аватар", Director = "Джеймс Кэмерон", ReleaseYear = 2009, Rating = 7.9, Duration = 162 });
            movies.Add(new Movie { Title = "Терминатор", Director = "Джеймс Кэмерон", ReleaseYear = 1984, Rating = 8.1, Duration = 107 });
            movies.Add(new Movie { Title = "Комната", Director = "Томми Вайсо", ReleaseYear = 2003, Rating = 3.6, Duration = 99 });
            var goodMovies = movies.Where(m => m.Rating >= 7.5);
            var sortedMovies = goodMovies.OrderBy(m => m.ReleaseYear);
            var groupedMovies = sortedMovies.GroupBy(m => m.Director);
            Console.WriteLine("Фильмы с рейтингом не ниже 7.5:");
            foreach (var movie in sortedMovies)
            {
                Console.WriteLine(movie.Title + " | " + movie.ReleaseYear + " | " + movie.Rating);
            }
            foreach (var group in groupedMovies)
            {
                double averageDuration = group.Average(m => m.Duration);
                Console.WriteLine("Режиссёр: " + group.Key);
                Console.WriteLine("Средняя длительность: " + averageDuration.ToString("F2") + " мин."); Console.WriteLine();
            }
        }
    }
    struct Movie
    {
        public string Title;
        public string Director;
        public int ReleaseYear;
        public double Rating;
        public int Duration;
    }

}