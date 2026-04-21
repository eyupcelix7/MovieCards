using Microsoft.Data.SqlClient;
using MovieCards.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCards.Database
{
    public static class Database
    {
        private static string ConnectionString => "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MovieCardsDb;Integrated Security=True;";


        // MOVIES
        public static List<Movie> GetAllMovies()
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM Movies";
            using var reader = comm.ExecuteReader();
            List<Movie> newList = new();
            while (reader.Read())
            {
                newList.Add(new Movie()
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString()!,
                    OriginalName = reader["OriginalName"].ToString()!,
                    Date = DateOnly.FromDateTime((DateTime)reader["Date"]),
                    Duration = (TimeSpan)reader["Duration"],
                    Genre = reader["Genre"].ToString()!,
                    Summary = reader["Summary"].ToString()!,
                    Imdb = (decimal)reader["Imdb"]
                });
            }
            return newList;
        }
        public static Movie GetMovieById(int id)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM Movies WHERE Id = @id";
            comm.Parameters.AddWithValue("@id", id);
            using var reader = comm.ExecuteReader();
            if (!reader.Read()) return null!;

            var movie = new Movie()
            {
                Id = (int)reader["Id"],
                Name = reader["Name"].ToString()!,
                OriginalName = reader["OriginalName"].ToString()!,
                Date = DateOnly.FromDateTime((DateTime)reader["Date"]),
                Duration = (TimeSpan)reader["Duration"],
                Genre = reader["Genre"].ToString()!,
                Summary = reader["Summary"].ToString()!,
                Imdb = (decimal)reader["Imdb"]
            };
            reader.Close();
            return movie;
        }
        public static int AddMovie(Movie movie)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                INSERT INTO Movies (Name, OriginalName, Duration, Genre, Summary, Date, Imdb)
                                Values (@name, @originalName, @duration, @genre, @summary, @date, @imdb);
                                SELECT SCOPE_IDENTITY();";
            comm.Parameters.AddWithValue("@name", movie.Name);
            comm.Parameters.AddWithValue("@originalName", movie.OriginalName);
            comm.Parameters.AddWithValue("@duration", movie.Duration);
            comm.Parameters.AddWithValue("@genre", movie.Genre);
            comm.Parameters.AddWithValue("@summary", movie.Summary);
            comm.Parameters.AddWithValue("@date", movie.Date);
            comm.Parameters.AddWithValue("@imdb", movie.Imdb);

            var result = comm.ExecuteScalar();

            return Convert.ToInt32(result);
        }
        public static void UpdateMovie(Movie movie)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                UPDATE Movies SET Name=@name, OriginalName=@originalName, Duration=@duration, Genre=@genre, Summary=@summary, Date=@date, Imdb=@imdb WHERE Id=@id";
            comm.Parameters.AddWithValue("@id", movie.Id);
            comm.Parameters.AddWithValue("@name", movie.Name);
            comm.Parameters.AddWithValue("@originalName", movie.OriginalName);
            comm.Parameters.AddWithValue("@duration", movie.Duration);
            comm.Parameters.AddWithValue("@genre", movie.Genre);
            comm.Parameters.AddWithValue("@summary", movie.Summary);
            comm.Parameters.AddWithValue("@date", movie.Date);
            comm.Parameters.AddWithValue("@imdb", movie.Imdb);

            comm.ExecuteNonQuery();
        }
        public static void DeleteMovie(int id)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "DELETE FROM Movies WHERE Id = @id";
            comm.Parameters.AddWithValue("@id", id);
            comm.ExecuteNonQuery();
        }
        
        // ACTORS
        public static List<Actor> GetAllActors()
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM Actors";
            using var reader = comm.ExecuteReader();
            List<Actor> newList = new();
            while (reader.Read())
            {
                newList.Add(new Actor()
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString()!,
                    BornDate = DateOnly.FromDateTime((DateTime)reader["BornDate"]),
                    Nationality = reader["Nationality"].ToString()!
                });
            }
            return newList;
        }
        public static Actor GetActorById(int id)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM Actors WHERE Id = @id";
            comm.Parameters.AddWithValue("@id", id);
            using var reader = comm.ExecuteReader();
            if (!reader.Read()) return null!;

            var actor = new Actor()
            {
                Id = (int)reader["Id"],
                Name = reader["Name"].ToString()!,
                BornDate = DateOnly.FromDateTime((DateTime)reader["BornDate"]),
                Nationality = reader["Nationality"].ToString()!
            };
            reader.Close();
            return actor;
        }
        public static void AddActor(Actor actor)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                INSERT INTO Actors (Name, BornDate, Nationality)
                                Values (@name, @bornDate, @nationality)";
            comm.Parameters.AddWithValue("@name", actor.Name);
            comm.Parameters.AddWithValue("@bornDate", actor.BornDate);
            comm.Parameters.AddWithValue("@nationality", actor.Nationality);

            comm.ExecuteNonQuery();
        }
        public static void UpdateActor(Actor actor)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                UPDATE Actors SET Name=@name, BornDate=@bornDate, Nationality=@nationality WHERE Id=@id";
            comm.Parameters.AddWithValue("@id", actor.Id);
            comm.Parameters.AddWithValue("@name", actor.Name);
            comm.Parameters.AddWithValue("@bornDate", actor.BornDate);
            comm.Parameters.AddWithValue("@nationality", actor.Nationality);

            comm.ExecuteNonQuery();
        }
        public static void DeleteActor(int id)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "DELETE FROM Actors WHERE Id = @id";
            comm.Parameters.AddWithValue("@id", id);
            comm.ExecuteNonQuery();
        }

        // DIRECTORS
        public static List<Director> GetAllDirector()
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM Directors";
            using var reader = comm.ExecuteReader();
            List<Director> newList = new();
            while (reader.Read())
            {
                newList.Add(new Director()
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString()!
                });
            }
            return newList;
        }
        public static Director GetDirectorById(int id)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM Directors WHERE Id = @id";
            comm.Parameters.AddWithValue("@id", id);
            using var reader = comm.ExecuteReader();
            if (!reader.Read()) return null!;

            var director = new Director()
            {
                Id = (int)reader["Id"],
                Name = reader["Name"].ToString()!
            };
            reader.Close();
            return director;
        }
        public static void AddDirector(Director director)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                INSERT INTO Directors (Name)
                                Values (@name)";
            comm.Parameters.AddWithValue("@name", director.Name);
            comm.ExecuteNonQuery();
        }
        public static void UpdateDirector(Director director)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                UPDATE Directors SET Name=@name, WHERE Id=@id";
            comm.Parameters.AddWithValue("@id", director.Id);
            comm.Parameters.AddWithValue("@name", director.Name);

            comm.ExecuteNonQuery();
        }
        public static void DeleteDirector(int id)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "DELETE FROM Directors WHERE Id = @id";
            comm.Parameters.AddWithValue("@id", id);
            comm.ExecuteNonQuery();
        }
    
        public static List<MovieActor> GetActorsByMovie(int movieId)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM MovieActors WHERE MovieId = @movieId";
            comm.Parameters.AddWithValue("@movieId", movieId);
            using var reader = comm.ExecuteReader();
            List<MovieActor> newList = new();
            while (reader.Read())
            {
                newList.Add(new MovieActor()
                {
                    MovieId = (int)reader["MovieId"],
                    ActorId = (int)reader["ActorId"]
                });
            }
            return newList;
        }
        public static List<MovieDirector> GetDirectorsByMovie(int movieId)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = "SELECT * FROM MovieDirectors WHERE MovieId = @movieId";
            comm.Parameters.AddWithValue("@movieId", movieId);
            using var reader = comm.ExecuteReader();
            List<MovieDirector> newList = new();
            while (reader.Read())
            {
                newList.Add(new MovieDirector()
                {
                    MovieId = (int)reader["MovieId"],
                    DirectorId = (int)reader["DirectorId"]
                });
            }
            return newList;
        }
        public static void AddMovieActor(MovieActor movieActor)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                INSERT INTO MovieActors (MovieId, ActorId)
                                Values (@movieId, @actorId)";
            comm.Parameters.AddWithValue("@movieId", movieActor.MovieId);
            comm.Parameters.AddWithValue("@actorId", movieActor.ActorId);
            comm.ExecuteNonQuery();
        }
        public static void AddMovieDirector(MovieDirector movieDirector)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var comm = connection.CreateCommand();
            comm.CommandText = @"
                                INSERT INTO MovieDirectors (MovieId, DirectorId)
                                Values (@movieId, @directorId)";
            comm.Parameters.AddWithValue("@movieId", movieDirector.MovieId);
            comm.Parameters.AddWithValue("@directorId", movieDirector.DirectorId);
            comm.ExecuteNonQuery();
        }

    }
}
