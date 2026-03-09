using AppPeliculas.Models;
using AppPeliculas.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace AppPeliculas.ViewModels
{
    public class PeliculasViewModel : INotifyPropertyChanged
    {
        private readonly PeliculasService _service;

        public ObservableCollection<Pelicula> Peliculas { get; } = new ObservableCollection<Pelicula>();

        public ICommand CargarCommand { get; }
        public ICommand CrearCommand { get; }
        public ICommand BorrarCommand { get; }

        private bool _estaOcupado;
        public bool EstaOcupado
        {
            get => _estaOcupado;
            set
            {
                _estaOcupado = value;
                OnPropertyChanged();
            }
        }

        private bool _estiloA = true;
        public bool EstiloA
        {
            get => _estiloA;
            set
            {
                _estiloA = value;
                OnPropertyChanged();
            }
        }

        public PeliculasViewModel(PeliculasService service)
        {
            _service = service;

            CargarCommand = new Command(async () => await CargarPeliculas());

            CrearCommand = new Command(async () => await CrearPelicula());

            BorrarCommand = new Command<int>(async (id) => await BorrarPelicula(id));
        }

        private async Task CargarPeliculas()
        {
            if (EstaOcupado) return;

            EstaOcupado = true;

            Peliculas.Clear();

            var lista = await _service.GetPeliculasAsync();

            foreach (var p in lista)
                Peliculas.Add(p);

            EstaOcupado = false;
        }

        private async Task CrearPelicula()
        {
            var page = new Views.NuevaPeliculaPage(this);

            await Shell.Current.Navigation.PushAsync(page);
        }

        public async Task AgregarPeliculaDesdeFormulario(Pelicula pelicula)
        {
            await _service.CrearPeliculaAsync(pelicula);

            Peliculas.Add(pelicula);
        }

        private async Task BorrarPelicula(int id)
        {
            await _service.BorrarPeliculaAsync(id);

            var peli = Peliculas.FirstOrDefault(p => p.Id == id);

            if (peli != null)
                Peliculas.Remove(peli);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}