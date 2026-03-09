namespace AppPeliculas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("NuevaPeliculaPage", typeof(Views.NuevaPeliculaPage));
        }
    }
}