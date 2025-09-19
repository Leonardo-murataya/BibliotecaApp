namespace BibliotecaApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AgregarLibro), typeof(AgregarLibro));
            Routing.RegisterRoute(nameof(EditarLibro), typeof(EditarLibro));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        }
    }
}
