using System;
using System.Collections;
using System.Collections.Generic;

namespace CinemaApp
{
    public enum Genre
    {
        Action,
        Comedy,
        Drama,
        Horror,
        Fantasy,
        Thriller,
        Documentary
    }

    public class Director : ICloneable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int BirthYear { get; set; }

        public Director(string firstName, string lastName, int birthYear)
        {
            FirstName = firstName;
            LastName = lastName;
            BirthYear = birthYear;
        }

        public object Clone()
        {
            return new Director(FirstName, LastName, BirthYear);
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName} ({BirthYear})";
        }
    }

    public class Movie : IComparable<Movie>, ICloneable
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Director Director { get; set; }
        public string Country { get; set; }
        public Genre Genre { get; set; }
        public int Year { get; set; }
        public double Rating { get; set; }

        public Movie(string title, string description, Director director,
                     string country, Genre genre, int year, double rating)
        {
            Title = title;
            Description = description;
            Director = director;
            Country = country;
            Genre = genre;
            Year = year;
            Rating = rating;
        }

        public int CompareTo(Movie other)
        {
            return Title.CompareTo(other.Title);
        }

        public object Clone()
        {
            return new Movie(
                Title,
                Description,
                (Director)Director.Clone(),
                Country,
                Genre,
                Year,
                Rating);
        }

        public override string ToString()
        {
            return $"Назва: {Title}, Жанр: {Genre}, Рік: {Year}, " +
                   $"Рейтинг: {Rating}, Режисер: {Director}";
        }
    }

    public class RatingComparer : IComparer<Movie>
    {
        public int Compare(Movie x, Movie y)
        {
            return x.Rating.CompareTo(y.Rating);
        }
    }

    public class YearComparer : IComparer<Movie>
    {
        public int Compare(Movie x, Movie y)
        {
            return x.Year.CompareTo(y.Year);
        }
    }

    public class DirectorComparer : IComparer<Movie>
    {
        public int Compare(Movie x, Movie y)
        {
            return string.Compare(
                x.Director.LastName,
                y.Director.LastName,
                StringComparison.Ordinal);
        }
    }

    public class Cinema : IEnumerable<Movie>
    {
        private List<Movie> movies = new List<Movie>();

        public void AddMovie(Movie movie)
        {
            movies.Add(movie);
        }

        public void Sort(IComparer<Movie> comparer)
        {
            movies.Sort(comparer);
        }

        public void Sort()
        {
            movies.Sort();
        }

        public IEnumerator<Movie> GetEnumerator()
        {
            return movies.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            string result = "Список фільмів:\n";

            foreach (var movie in movies)
            {
                result += movie + "\n";
            }

            return result;
        }
    }

    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema();

            cinema.AddMovie(new Movie(
                "Inception",
                "Science fiction film",
                new Director("Christopher", "Nolan", 1970),
                "USA",
                Genre.Fantasy,
                2010,
                8.8));

            cinema.AddMovie(new Movie(
                "Titanic",
                "Romantic drama",
                new Director("James", "Cameron", 1954),
                "USA",
                Genre.Drama,
                1997,
                7.9));

            cinema.AddMovie(new Movie(
                "Interstellar",
                "Space adventure",
                new Director("Christopher", "Nolan", 1970),
                "USA",
                Genre.Fantasy,
                2014,
                8.7));

            Console.WriteLine("Початковий список:");
            Console.WriteLine(cinema);

            cinema.Sort(new RatingComparer());
            Console.WriteLine("Сортування за рейтингом:");
            Console.WriteLine(cinema);

            cinema.Sort(new YearComparer());
            Console.WriteLine("Сортування за роком:");
            Console.WriteLine(cinema);

            cinema.Sort();
            Console.WriteLine("Сортування за назвою:");
            Console.WriteLine(cinema);

            Movie copy = (Movie)cinema.GetEnumerator().Current?.Clone();
        }
    }
}