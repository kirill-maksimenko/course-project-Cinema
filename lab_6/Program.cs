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
            List<Film> films = new List<Film>();
            Dictionary<int, Film> filmDictionary = new Dictionary<int, Film>();
            int nextId = 1;
            HashSet<string> directors = new HashSet<string>();
            int count = 3;
            films.Add(new Film
            {
                Title = "Интерстеллар",
                Duration = 169,
                TicketPrice = 450,
                Director = "Кристофер Нолан",
                ReleaseYear = 2014,
                Rating = 8.7
            });

            films.Add(new Film
            {
                Title = "Начало",
                Duration = 148,
                TicketPrice = 400,
                Director = "Кристофер Нолан",
                ReleaseYear = 2010,
                Rating = 8.8
            });

            films.Add(new Film
            {
                Title = "Матрица",
                Duration = 136,
                TicketPrice = 350,
                Director = "Вачовски",
                ReleaseYear = 1999,
                Rating = 8.7
            });
            foreach (Film film in films)
            {
                filmDictionary.Add(nextId, film);
                nextId++;
            }
            foreach (Film film in films)
            {
                directors.Add(film.Director);
            }
            string choice;
            do
            {
                Console.Clear();
                Console.WriteLine("=== КИНОТЕАТР ===");
                Console.WriteLine("1. Показать фильмы");
                Console.WriteLine("2. Добавить фильм");
                Console.WriteLine("3. Показать словарь фильмов");
                Console.WriteLine("4. Показать уникальных режиссёров");
                Console.WriteLine("5. Анализ фильмов (LINQ)");
                Console.WriteLine("6. Удалить фильм");
                Console.WriteLine("7. Найти фильм");
                Console.WriteLine("8. Редактировать фильм");
                Console.WriteLine("9. Сортировать фильмы");
                Console.WriteLine("10. Выход");
                Console.Write("Выберите действие: ");
                choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ShowFilms(films); break;

                    case "2":
                        AddFilm(films, filmDictionary, directors, ref nextId); break;

                    case "3":
                        ShowDictionary(filmDictionary);
                        break;

                    case "4":
                        ShowDirectors(directors);
                        break;

                    case "5":
                        AnalyzeFilms(films);
                        break;

                    case "6":
                        DeleteFilm(films, filmDictionary, directors);
                        break;

                    case "7":
                        SearchFilm(films);
                        break;

                    case "8":
                        EditFilm(films, filmDictionary, directors);
                        break;

                    case "9":
                        SortFilms(films);
                        break;

                    case "10":
                        Console.WriteLine("Выход из программы");
                        break;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            } 
            while (choice != "10");
        }
        static void ShowFilms(List<Film> films)
        {
            Console.Clear();
            Console.WriteLine("\n=== СПИСОК ФИЛЬМОВ ===");
            foreach (Film film in films)
            {
                Console.WriteLine("Название: " + film.Title);
                Console.WriteLine("Продолжительность: " + film.Duration + " мин.");
                Console.WriteLine("Цена билета: " + film.TicketPrice + " руб.");
                Console.WriteLine("Режиссёр: " + film.Director);
                Console.WriteLine("Год выпуска: " + film.ReleaseYear);
                Console.WriteLine("Рейтинг: " + film.Rating);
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
        static void ShowDictionary(Dictionary<int, Film> filmDictionary)
        {
            Console.Clear();
            Console.WriteLine("=== СЛОВАРЬ ФИЛЬМОВ ===");

            foreach (KeyValuePair<int, Film> item in filmDictionary)
            {
                Console.WriteLine("ID: " + item.Key);
                Console.WriteLine("Название: " + item.Value.Title);
                Console.WriteLine("------------------------");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
        static void ShowDirectors(HashSet<string> directors)
        {
            Console.Clear();
            Console.WriteLine("=== УНИКАЛЬНЫЕ РЕЖИССЁРЫ ===");

            foreach (string director in directors)
            {
                Console.WriteLine(director);
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
        static void AnalyzeFilms(List<Film> films)
        {
            string choice;

            do
            {
                Console.Clear();
                Console.WriteLine("=== АНАЛИЗ ФИЛЬМОВ (LINQ) ===");
                Console.WriteLine("1. Фильмы с рейтингом от 7.5");
                Console.WriteLine("2. Сортировка по году выпуска");
                Console.WriteLine("3. Группировка по режиссёрам");
                Console.WriteLine("4. Средняя длительность фильмов режиссёров");
                Console.WriteLine("0. Вернуться в главное меню");
                Console.Write("Выберите действие: ");

                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("=== ФИЛЬМЫ С РЕЙТИНГОМ ОТ 7.5 ===");
                        var goodFilms = films.Where(f => f.Rating >= 7.5);
                        foreach (Film film in goodFilms)
                        {
                            Console.WriteLine(film.Title + " | Рейтинг: " + film.Rating);
                        }
                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("=== СОРТИРОВКА ПО ГОДУ ВЫПУСКА ===");
                        var sortedFilms = films.OrderBy(f => f.ReleaseYear);
                        foreach (Film film in sortedFilms)
                        {
                            Console.WriteLine(film.Title + " | Год: " + film.ReleaseYear);
                        }
                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("=== ГРУППИРОВКА ПО РЕЖИССЁРАМ ===");
                        var groupedFilms = films.GroupBy(f => f.Director);
                        foreach (var group in groupedFilms)
                        {
                            Console.WriteLine("\nРежиссёр: " + group.Key);

                            foreach (Film film in group)
                            {
                                Console.WriteLine("- " + film.Title);
                            }
                        }
                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("=== СРЕДНЯЯ ДЛИТЕЛЬНОСТЬ ФИЛЬМОВ ===");
                        var durationGroups = films.GroupBy(f => f.Director);
                        foreach (var group in durationGroups)
                        {
                            double averageDuration = group.Average(f => f.Duration);

                            Console.WriteLine("Режиссёр: " + group.Key);
                            Console.WriteLine("Средняя длительность: " + averageDuration.ToString("F2") + " мин.");
                            Console.WriteLine("------------------------");
                        }
                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }

            } while (choice != "0");
        }
        static void AddFilm(List<Film> films, Dictionary<int, Film> filmDictionary, HashSet<string> directors, ref int nextId)
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ ФИЛЬМА ===\n");
            int duration;
            double price;
            int releaseYear;
            double rating;
            string title;
            string director;
            Console.Write("Введите название фильма: ");
            title = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Ошибка! Название не может быть пустым.");
                Console.Write("Повторите ввод: ");
                title = Console.ReadLine();
            }
            Console.Write("Введите режиссёра фильма: ");
            director = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(director))
            {
                Console.WriteLine("Ошибка! Имя режиссёра не может быть пустым.");
                Console.Write("Повторите ввод: ");
                director = Console.ReadLine();
            }
            Console.Write("Введите продолжительность фильма (мин): ");
            while (!int.TryParse(Console.ReadLine(), out duration) || duration <= 0)
            {
                Console.WriteLine("Ошибка! Введите положительное целое число.");
                Console.Write("Повторите ввод: ");
            }
            Console.Write("Введите год выпуска фильма: ");
            while (!int.TryParse(Console.ReadLine(), out releaseYear) || releaseYear < 1888 || releaseYear > 2026)
            {
                Console.WriteLine("Ошибка! Введите корректный год выпуска.");
                Console.Write("Повторите ввод: ");
            }
            Console.Write("Введите рейтинг фильма (от 0 до 10): ");
            while (!double.TryParse(Console.ReadLine(), out rating) || rating < 0 || rating > 10)
            {
                Console.WriteLine("Ошибка! Рейтинг должен быть от 0 до 10.");
                Console.Write("Повторите ввод: ");
            }
            Console.Write("Введите цену билета: ");
            while (!double.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.WriteLine("Ошибка! Введите положительное число.");
                Console.Write("Повторите ввод: ");
            }
            Film newFilm = new Film();
            newFilm.Title = title;
            newFilm.Duration = duration;
            newFilm.TicketPrice = price;
            newFilm.Director = director;
            newFilm.ReleaseYear = releaseYear;
            newFilm.Rating = rating;
            films.Add(newFilm);
            filmDictionary.Add(nextId, newFilm);
            nextId++;
            directors.Add(newFilm.Director);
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
        static void DeleteFilm(List<Film> films, Dictionary<int, Film> filmDictionary, HashSet<string> directors)
        {
            Console.Clear();
            Console.Write("Введите название фильма для удаления: ");
            string title = Console.ReadLine();
            int index = -1;
            for (int i = 0; i < films.Count; i++)
            {
                if (films[i].Title.ToLower() == title.ToLower())
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            {
                Console.WriteLine("Фильм не найден!");
                Console.ReadKey();
                return;
            }
            try
            {
                films.RemoveAt(index);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Ошибка: такого элемента не существует!");
                Console.ReadKey();
                return;
            }
            int idToDelete = -1;
            foreach (KeyValuePair<int, Film> item in filmDictionary)
            {
                if (item.Value.Title.ToLower() == title.ToLower())
                {
                    idToDelete = item.Key;
                    break;
                }
            }
            if (idToDelete != -1)
            {
                filmDictionary.Remove(idToDelete);
            }
            directors.Clear();
            foreach (Film film in films)
            {
                directors.Add(film.Director);
            }
            Console.WriteLine("Фильм успешно удалён!");
            Console.ReadKey();
        }
        static void SearchFilm(List<Film> films)
        {
            Console.Clear();
            Console.Write("Введите название фильма для поиска: ");
            string title = Console.ReadLine();
            bool found = false;
            foreach (Film film in films)
            {
                if (film.Title.ToLower().Contains(title.ToLower()))
                {
                    Console.WriteLine("--------------------");
                    Console.WriteLine("Название: " + film.Title);
                    Console.WriteLine("Режиссёр: " + film.Director);
                    Console.WriteLine("Год выпуска: " + film.ReleaseYear);
                    Console.WriteLine("Рейтинг: " + film.Rating);
                    Console.WriteLine("Длительность: " + film.Duration);
                    Console.WriteLine("Цена билета: " + film.TicketPrice);

                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("Фильмы не найдены!");
            }
            Console.ReadKey();
        }
        static void EditFilm(List<Film> films, Dictionary<int, Film> filmDictionary, HashSet<string> directors)
        {
            Console.Clear();

            Console.Write("Введите название фильма для редактирования: ");
            string title = Console.ReadLine();

            int index = -1;

            for (int i = 0; i < films.Count; i++)
            {
                if (films[i].Title.ToLower() == title.ToLower())
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Фильм не найден!");
                Console.ReadKey();
                return;
            }

            Film film = films[index];

            Console.Write("Новое название: ");
            film.Title = Console.ReadLine();

            Console.Write("Новый режиссёр: ");
            film.Director = Console.ReadLine();

            try
            {
                Console.Write("Новый год выпуска: ");
                film.ReleaseYear = int.Parse(Console.ReadLine());

                Console.Write("Новый рейтинг: ");
                film.Rating = double.Parse(Console.ReadLine());

                Console.Write("Новая длительность: ");
                film.Duration = int.Parse(Console.ReadLine());

                Console.Write("Новая цена билета: ");
                film.TicketPrice = double.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введено не число!");
                Console.ReadKey();
                return;
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число слишком большое!");
                Console.ReadKey();
                return;
            }

            films[index] = film;
            foreach (int id in filmDictionary.Keys.ToList())
            {
                if (filmDictionary[id].Title.ToLower() == title.ToLower())
                {
                    filmDictionary[id] = film;
                    break;
                }
            }
            directors.Clear();
            foreach (Film item in films)
            {
                directors.Add(item.Director);
            }
            Console.WriteLine("Фильм успешно отредактирован!");
            Console.ReadKey();
        }
        static void SortFilms(List<Film> films)
        {
            Console.Clear();

            films.Sort((film1, film2) => film1.ReleaseYear.CompareTo(film2.ReleaseYear));

            Console.WriteLine("Фильмы отсортированы по году выпуска!");

            foreach (Film film in films)
            {
                Console.WriteLine(film.ReleaseYear + " — " + film.Title);
            }

            Console.ReadKey();
        }
    }
    public struct Film
    {
        public string Title;
        public int Duration;
        public double TicketPrice;
        public string Director;
        public int ReleaseYear;
        public double Rating;
    }
}