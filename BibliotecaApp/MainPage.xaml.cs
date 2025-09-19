using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace BibliotecaApp
{
    public partial class MainPage : ContentPage
    {
        public record Libro(int Id, string Titulo, string Autor, string Genero, int AnioPublicacion, string UrlPortada);

        ObservableCollection<Libro> librosFiltrados = new ObservableCollection<Libro>();
        List<Libro> todosLosLibros = new List<Libro>();
        HttpClient cliente = new HttpClient { BaseAddress = new Uri("https://r8zjnzmw-3000.usw3.devtunnels.ms/") };

        public MainPage()
        {
            InitializeComponent();
            ListaLibros.ItemsSource = librosFiltrados;
        }

        private void BtnAgregarLibro_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(AgregarLibro));
        }

        private void EntryBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            string textoBusqueda = e.NewTextValue?.ToLower() ?? "";
            librosFiltrados.Clear();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                foreach (var libro in todosLosLibros)
                    librosFiltrados.Add(libro);
            }
            else
            {
                var librosFiltrados_temp = todosLosLibros
                    .Where(l => l.Titulo.ToLower().Contains(textoBusqueda))
                    .ToList();

                foreach (var libro in librosFiltrados_temp)
                    librosFiltrados.Add(libro);
            }
        }

        private async Task CargarLibros()
        {
            try
            {
                var response = await cliente.GetAsync("libros");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var lista = JsonConvert.DeserializeObject<List<Libro>>(json);

                    todosLosLibros.Clear();
                    todosLosLibros.AddRange(lista);

                    EntryBuscar_TextChanged(EntryBuscar, new TextChangedEventArgs("", EntryBuscar.Text));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo cargar libros: {ex.Message}", "OK");
            }
        }

        private async void ButtonEditar_Clicked(object sender, EventArgs e)
        {
            try
            {
                Button button = sender as Button;
                Libro libro = (Libro)button.CommandParameter;

                var parametros = new Dictionary<string, object>
                {
                    ["Id"] = libro.Id,
                    ["Titulo"] = libro.Titulo,
                    ["Autor"] = libro.Autor,
                    ["Genero"] = libro.Genero,
                    ["AnioPublicacion"] = libro.AnioPublicacion,
                    ["UrlPortada"] = libro.UrlPortada
                };

                await Shell.Current.GoToAsync(nameof(EditarLibro), parametros);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al navegar: {ex.Message}", "OK");
            }
        }

        private async void ButtonEliminar_Clicked(object sender, EventArgs e)
        {
            try
            {
                Button button = sender as Button;
                Libro libro = (Libro)button.CommandParameter;

                bool respuesta = await DisplayAlert(
                    "Confirmar eliminación",
                    $"¿Está seguro de eliminar el libro '{libro.Titulo}'?",
                    "SI", "NO"
                );

                if (respuesta)
                {
                    var response = await cliente.GetAsync($"eliminar-libro?id={libro.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Éxito", "Libro eliminado correctamente", "OK");
                        await CargarLibros();
                    }
                    else
                    {
                        await DisplayAlert("Error", "No se pudo eliminar el libro", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al eliminar libro: {ex.Message}", "OK");
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarLibros();
        }
    }
}