using AppPeliculas.Models;
using System.Text.Json;

namespace AppPeliculas.Services
{
    public class PeliculasService
    {
        private List<Pelicula> _peliculas = new();

        public async Task<List<Pelicula>> GetPeliculasAsync()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("peliculas.json");

            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            _peliculas = JsonSerializer.Deserialize<List<Pelicula>>(json) ?? new List<Pelicula>();

            return _peliculas;
        }

        public async Task CrearPeliculaAsync(Pelicula pelicula)
        {
            await Task.Delay(200);

            pelicula.Id = _peliculas.Count == 0 ? 1 : _peliculas.Max(p => p.Id) + 1;

            _peliculas.Add(pelicula);
        }

        public async Task BorrarPeliculaAsync(int id)
        {
            await Task.Delay(200);

            var peli = _peliculas.FirstOrDefault(p => p.Id == id);

            if (peli != null)
                _peliculas.Remove(peli);
        }

        public async Task ActualizarPeliculaAsync(Pelicula pelicula)
        {
            await Task.Delay(200);

            var peli = _peliculas.FirstOrDefault(p => p.Id == pelicula.Id);

            if (peli != null)
            {
                peli.Titulo = pelicula.Titulo;
                peli.Genero = pelicula.Genero;
                peli.Actores = pelicula.Actores;
                peli.Rating = pelicula.Rating;
            }
        }
    }
}
