namespace AppPeliculas.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public Genero Genero { get; set; }

        public List<string> Actores { get; set; }

        public double Rating { get; set; }
    }
}
