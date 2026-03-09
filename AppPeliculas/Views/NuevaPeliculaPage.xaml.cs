using AppPeliculas.Models;
using AppPeliculas.ViewModels;

namespace AppPeliculas.Views;

public partial class NuevaPeliculaPage : ContentPage
{
    private PeliculasViewModel _viewModel;

    public NuevaPeliculaPage(PeliculasViewModel vm)
    {
        InitializeComponent();
        _viewModel = vm;
    }

    private async void Guardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            double rating = 0;
            double.TryParse(ratingEntry.Text, out rating);

            var pelicula = new Pelicula
            {
                Titulo = tituloEntry.Text,

                Genero = new Genero
                {
                    Nombre = generoEntry.Text,
                    Categoria = categoriaEntry.Text
                },

                Actores = actoresEntry.Text?
                    .Split(',')
                    .Select(a => a.Trim())
                    .ToList() ?? new List<string>(),

                Rating = rating
            };

            await _viewModel.AgregarPeliculaDesdeFormulario(pelicula);

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}