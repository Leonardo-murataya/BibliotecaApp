namespace BibliotecaApp
{
    public partial class AgregarLibro : ContentPage
    {
        HttpClient cliente = new HttpClient { BaseAddress = new Uri("https://r8zjnzmw-3000.usw3.devtunnels.ms/") };

        public AgregarLibro()
        {
            InitializeComponent();
        }

        private async void ButtonGuardar_Clicked(object sender, EventArgs e)
        {
            string tituloTxt = titulo.Text;
            string autorTxt = autor.Text;
            string generoTxt = genero.Text;
            string anioTxt = anioPublicacion.Text;
            string urlPortadaTxt = urlPortada.Text;

            if (string.IsNullOrWhiteSpace(tituloTxt) || string.IsNullOrWhiteSpace(autorTxt) ||
                string.IsNullOrWhiteSpace(generoTxt) || string.IsNullOrWhiteSpace(anioTxt))
            {
                await DisplayAlert("Error", "Todos los campos excepto la URL son obligatorios", "OK");
                return;
            }

            if (!int.TryParse(anioTxt, out int anioPublicacionInt))
            {
                await DisplayAlert("Error", "El año de publicación debe ser un número válido", "OK");
                return;
            }

            try
            {
                string url = $"agregar-libro?titulo={Uri.EscapeDataString(tituloTxt)}&autor={Uri.EscapeDataString(autorTxt)}" +
                            $"&genero={Uri.EscapeDataString(generoTxt)}&anioPublicacion={anioPublicacionInt}" +
                            $"&urlPortada={Uri.EscapeDataString(urlPortadaTxt)}";

                var response = await cliente.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Éxito", "Libro agregado correctamente", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo agregar el libro", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}