using System;
using PeliculasApp.Application;
using PeliculasApp.Core;

Console.WriteLine("Bienvenido a la aplicación de Películas!");
Console.WriteLine("--------------------------------------\n");

MovieService movieService = new MovieService();

// 1. Consulta las peliculas de accion en el sistema
Console.WriteLine("1. Películas de Acción:");
var actionMovies = movieService.GetActionMovies();
foreach (var movie in actionMovies)
{
    Console.WriteLine($"- {movie.Nombre} ({movie.AnioDeEstreno})");
}
Console.WriteLine("\n");

// 2. Consultar los actores que han trabajado en peliculas de terror
Console.WriteLine("2. Actores que han trabajado en Películas de Terror:");
var horrorMovieActors = movieService.GetActorsInHorrorMovies();
foreach (var actor in horrorMovieActors)
{
    Console.WriteLine($"- {actor.Nombre} ({actor.Pais})");
}
Console.WriteLine("\n");

// 3. Consultar a todos los actores australianos
Console.WriteLine("3. Actores Australianos:");
var australianActors = movieService.GetAustralianActors();
foreach (var actor in australianActors)
{
    Console.WriteLine($"- {actor.Nombre}");
}
Console.WriteLine("\n");

// 4. Consultar todas las peliculas con calificacion perfecta (10)
Console.WriteLine("4. Películas con Calificación Perfecta (10):");
var perfectlyRatedMovies = movieService.GetPerfectlyRatedMovies();
foreach (var movie in perfectlyRatedMovies)
{
    Console.WriteLine($"- {movie.Nombre} (Calificación: {movie.Calificacion})");
}
Console.WriteLine("\n");

Console.WriteLine("Fin de la consulta.");

