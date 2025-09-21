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
            
            // Configurar el evento de aparición de elementos para animaciones
            ListaLibros.ItemAppearing += OnItemAppearing;
        }

        private async void OnItemAppearing(object sender, ItemVisibilityEventArgs e)
        {
            // Obtener el ViewCell del elemento que está apareciendo
            if (ListaLibros.TemplatedItems.FirstOrDefault(item => item.BindingContext == e.Item) is ViewCell cell)
            {
                // Configurar el estado inicial para la animación
                cell.View.Opacity = 0;
                cell.View.TranslationY = -50; // Desplazamiento hacia arriba inicialmente
                cell.View.Scale = 0.8; // Escala inicial más pequeña

                // Animar la aparición con efecto de descenso suave
                await Task.WhenAll(
                    cell.View.FadeTo(1, 500, Easing.CubicOut), // Fade in
                    cell.View.TranslateTo(0, 0, 600, Easing.BounceOut), // Descenso con rebote
                    cell.View.ScaleTo(1, 400, Easing.CubicOut) // Escala a tamaño normal
                );
            }
        }

        private void BtnAgregarLibro_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(AgregarLibro));
        }

        private async void EntryBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            string textoBusqueda = e.NewTextValue?.ToLower() ?? "";
            
            // Limpiar la lista con una pequeña animación
            if (librosFiltrados.Count > 0)
            {
                await AnimateListClear();
            }

            librosFiltrados.Clear();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                await AddBooksWithAnimation(todosLosLibros);
            }
            else
            {
                var librosFiltrados_temp = todosLosLibros
                    .Where(l => l.Titulo.ToLower().Contains(textoBusqueda) || 
                               l.Autor.ToLower().Contains(textoBusqueda) || 
                               l.Genero.ToLower().Contains(textoBusqueda))
                    .ToList();

                await AddBooksWithAnimation(librosFiltrados_temp);
            }

            // Mostrar/ocultar el estado vacío
            EmptyStateLayout.IsVisible = librosFiltrados.Count == 0;
            if (EmptyStateLayout.IsVisible)
            {
                EmptyStateLayout.Opacity = 0;
                await EmptyStateLayout.FadeTo(1, 300);
            }
        }

        private async Task AnimateListClear()
        {
            // Animación sutil de desvanecimiento antes de limpiar
            await ListaLibros.FadeTo(0.3, 150);
            await Task.Delay(50);
            await ListaLibros.FadeTo(1, 150);
        }

        private async Task AddBooksWithAnimation(List<Libro> libros)
        {
            // Agregar libros con un pequeño retraso para crear efecto escalonado
            for (int i = 0; i < libros.Count; i++)
            {
                librosFiltrados.Add(libros[i]);
                
                // Pequeño retraso para crear efecto de cascada (solo si hay muchos libros)
                if (libros.Count > 5 && i < 10) // Limitar la animación a los primeros 10 elementos
                {
                    await Task.Delay(50);
                }
            }
        }

        private async Task CargarLibros()
        {
            try
            {
                // Mostrar indicador de carga si es necesario
                var loadingIndicator = new ActivityIndicator
                {
                    Color = Color.FromArgb("#00E5A3"),
                    IsRunning = true,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };

                var response = await cliente.GetAsync("libros");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var lista = JsonConvert.DeserializeObject<List<Libro>>(json);

                    todosLosLibros.Clear();
                    todosLosLibros.AddRange(lista);

                    // Limpiar y recargar con animación
                    librosFiltrados.Clear();
                    EmptyStateLayout.IsVisible = false;
                    
                    // Simular el evento de búsqueda para aplicar filtros y animaciones
                    EntryBuscar_TextChanged(EntryBuscar, new TextChangedEventArgs("", EntryBuscar.Text));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo cargar libros: {ex.Message}", "OK");
                EmptyStateLayout.IsVisible = true;
                if (EmptyStateLayout.IsVisible)
                {
                    EmptyStateLayout.Opacity = 0;
                    await EmptyStateLayout.FadeTo(1, 300);
                }
            }
        }

        private async void ButtonEditar_Clicked(object sender, EventArgs e)
        {
            try
            {
                Button button = sender as Button;
                Libro libro = (Libro)button.CommandParameter;

                // Pequeña animación del botón al hacer clic
                await button.ScaleTo(0.9, 50);
                await button.ScaleTo(1, 50);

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

                // Animación del botón al hacer clic
                await button.ScaleTo(0.9, 50);
                await button.ScaleTo(1, 50);

                bool respuesta = await DisplayAlert(
                    "Confirmar eliminación",
                    $"¿Está seguro de eliminar el libro '{libro.Titulo}'?",
                    "SI", "NO"
                );

                if (respuesta)
                {
                    // Animación de eliminación
                    if (button.Parent?.Parent?.Parent is Frame itemFrame)
                    {
                        await Task.WhenAll(
                            itemFrame.FadeTo(0, 300),
                            itemFrame.ScaleTo(0.8, 300),
                            itemFrame.TranslateTo(-300, 0, 300)
                        );
                    }

                    var response = await cliente.GetAsync($"eliminar-libro?id={libro.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Éxito", "Libro eliminado correctamente", "OK");
                        await CargarLibros();
                    }
                    else
                    {
                        await DisplayAlert("Error", "No se pudo eliminar el libro", "OK");
                        // Restaurar la visibilidad si falló la eliminación
                        if (button.Parent?.Parent?.Parent is Frame itemFrame2)
                        {
                            await Task.WhenAll(
                                itemFrame2.FadeTo(1, 200),
                                itemFrame2.ScaleTo(1, 200),
                                itemFrame2.TranslateTo(0, 0, 200)
                            );
                        }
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
            
            // Animación de entrada de la página
            this.Opacity = 0;
            await this.FadeTo(1, 300);
            
            await CargarLibros();
        }
    }
}