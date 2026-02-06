using System.Collections.Generic;

namespace PeliculasApp.Core
{
    public class Pelicula
    {
        public string Nombre { get; set; }
        public int AnioDeEstreno { get; set; }
        public string Tipo { get; set; } // e.g., Acción, Terror, Comedia, Drama
        public string Sinopsis { get; set; }
        public List<Actor> Actores { get; set; } = new List<Actor>();
        public int Calificacion { get; set; } // Assuming 1-10, or 1-5, 'perfecta' could be 10 or 5. Let's use 1-10 for now.
    }
}
