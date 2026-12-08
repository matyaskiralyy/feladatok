using MovieTheatre;
using System;
using System.Collections.Generic;

class Cinema
{
    public string Name { get; private set; }

    private int nrOfRooms;
    public int NrOfRooms
    {
        get { return nrOfRooms; }
        set
        {
            if (value < 0)

            nrOfRooms = value;
        }
    }

    public List<Movie> Movies { get; set; }

    public Dictionary<int, Movie> Screenings { get; set; }

    public Cinema(string name, int nrOfRooms, List<Movie> movies)
    {
        Name = name;
        NrOfRooms = nrOfRooms;
        Movies = movies;
        Screenings = new Dictionary<int, Movie>();
    }

    public Cinema(string name, int nrOfRooms)
    {
        Name = name;
        NrOfRooms = nrOfRooms;
        Movies = new List<Movie>();
        Screenings = new Dictionary<int, Movie>();
    }

    public void AddMovie(Movie movie)
    {
        Movies.Add(movie);
    }
}