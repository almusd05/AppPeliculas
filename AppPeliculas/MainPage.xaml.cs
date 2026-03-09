using AppPeliculas.ViewModels;

namespace AppPeliculas
{
    public partial class MainPage : ContentPage
    {

        public MainPage(PeliculasViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }


    }
}
