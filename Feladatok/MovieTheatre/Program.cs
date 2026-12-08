namespace MovieTheatre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie action1 = new Movie("Action 1", 110, 2026);
            Movie action2 = new Movie("Action 2", 139, 2026);
            Movie comedy1 = new Movie("Comedy 1", 123, 2025);
            Movie comedy2 = new Movie("Comedy 2", 98, 1994);
            Movie historical1 = new Movie("Historical 1", 76, 2000);


            Cinema puskas = new Cinema("Puskas", 4);
            puskas.Movies.Add(action1);
            puskas.Movies.Add(action2);
            puskas.Movies.Add(comedy1);
            puskas.Movies.Add(comedy2);
            puskas.Movies.Add(historical1);



            Console.WriteLine(puskas.Movies.Count);

            Console.WriteLine(puskas.Movies.Contains(action1));

            Console.WriteLine(puskas.Movies[2].Title);

            Movie newMovie = new Movie("New Movie", 120, 2026);

            puskas.Movies.Insert(2, newMovie);

            Console.WriteLine(puskas.Movies[2].Title);
            Console.WriteLine(puskas.Movies[3].Title);

            int maxLength = puskas.Movies.Max(m => m.Length);
            Console.WriteLine(maxLength);

            Movie longestMovie = puskas.Movies
                .First(m => m.Length == maxLength);

            Console.WriteLine(puskas.Movies.IndexOf(longestMovie));

            Console.WriteLine(longestMovie.Title);

            double average = puskas.Movies.Average(m => m.Length);
            Console.WriteLine(average);

            puskas.Screenings[1] = action1;

            puskas.Screenings[2] = action2;
            puskas.Screenings[3] = comedy1;
            puskas.Screenings[4] = historical1;

            Console.WriteLine(puskas.Screenings.Count);

            foreach (int key in puskas.Screenings.Keys)
            {
                Console.WriteLine(key);
            }

            foreach (Movie movie in puskas.Screenings.Values)
            {
                Console.WriteLine(movie.Title);
            }

            Console.WriteLine(puskas.Screenings.ContainsKey(2));

            if (puskas.Screenings.ContainsKey(2))
            {
                Console.WriteLine(puskas.Screenings[2].Title); 
            }
        }
    }
}
