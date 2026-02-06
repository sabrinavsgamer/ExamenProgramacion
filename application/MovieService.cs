using System.Collections.Generic;
using System.Linq;
using PeliculasApp.Core;

namespace PeliculasApp.Application
{
    public class MovieService
    {
        private List<Pelicula> _peliculas;
        private List<Actor> _actores;

        public MovieService()
        {
            // Initialize with mock data
            _actores = new List<Actor>
            {
                new Actor { Nombre = "Tom Hanks", Pais = "USA", Genero = "Male", Edad = 65 },
                new Actor { Nombre = "Nicole Kidman", Pais = "Australia", Genero = "Female", Edad = 54 },
                new Actor { Nombre = "Chris Hemsworth", Pais = "Australia", Genero = "Male", Edad = 38 },
                new Actor { Nombre = "Jamie Lee Curtis", Pais = "USA", Genero = "Female", Edad = 63 },
                new Actor { Nombre = "Johnny Depp", Pais = "USA", Genero = "Male", Edad = 58 },
                new Actor { Nombre = "Sigourney Weaver", Pais = "USA", Genero = "Female", Edad = 72 },
            };

            _peliculas = new List<Pelicula>
            {
                new Pelicula
                {
                    Nombre = "Rescatando al Soldado Ryan",
                    AnioDeEstreno = 1998,
                    Tipo = "Acción",
                    Sinopsis = "Un grupo de soldados busca a un paracaidista durante la Segunda Guerra Mundial.",
                    Actores = new List<Actor> { _actores[0] }, // Tom Hanks
                    Calificacion = 9
                },
                new Pelicula
                {
                    Nombre = "Halloween",
                    AnioDeEstreno = 1978,
                    Tipo = "Terror",
                    Sinopsis = "Un asesino psicópata persigue a una niñera.",
                    Actores = new List<Actor> { _actores[3] }, // Jamie Lee Curtis
                    Calificacion = 8
                },
                new Pelicula
                {
                    Nombre = "Thor: Ragnarok",
                    AnioDeEstreno = 2017,
                    Tipo = "Acción",
                    Sinopsis = "Thor debe detener a Hela, la diosa de la muerte.",
                    Actores = new List<Actor> { _actores[2] }, // Chris Hemsworth
                    Calificacion = 10
                },
                new Pelicula
                {
                    Nombre = "El Conjuro",
                    AnioDeEstreno = 2013,
                    Tipo = "Terror",
                    Sinopsis = "Investigadores paranormales ayudan a una familia acosada por una presencia oscura.",
                    Actores = new List<Actor>(),
                    Calificacion = 7
                },
                 new Pelicula
                {
                    Nombre = "Moulin Rouge!",
                    AnioDeEstreno = 2001,
                    Tipo = "Musical",
                    Sinopsis = "Un joven escritor se enamora de una cortesana.",
                    Actores = new List<Actor> { _actores[1] }, // Nicole Kidman
                    Calificacion = 9
                },
                new Pelicula
                {
                    Nombre = "Alien",
                    AnioDeEstreno = 1979,
                    Tipo = "Terror",
                    Sinopsis = "La tripulación de una nave espacial se encuentra con una forma de vida alienígena hostil.",
                    Actores = new List<Actor> { _actores[5] }, // Sigourney Weaver
                    Calificacion = 10
                }
            };
        }

        public IEnumerable<Pelicula> GetActionMovies()
        {
            return _peliculas.Where(p => p.Tipo == "Acción");
        }

        public IEnumerable<Actor> GetActorsInHorrorMovies()
        {
            return _peliculas
                .Where(p => p.Tipo == "Terror")
                .SelectMany(p => p.Actores)
                .Distinct();
        }

        public IEnumerable<Actor> GetAustralianActors()
        {
            return _actores.Where(a => a.Pais == "Australia");
        }

        public IEnumerable<Pelicula> GetPerfectlyRatedMovies()
        {
            return _peliculas.Where(p => p.Calificacion == 10);
        }
    }
}
