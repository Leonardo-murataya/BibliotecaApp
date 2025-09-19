using System.Web;

namespace BibliotecaApp
{
    public partial class EditarLibro : ContentPage, IQueryAttributable
    {
        public int libroId;
        HttpClient cliente = new HttpClient { BaseAddress = new Uri("https://r8zjnzmw-3000.usw3.devtunnels.ms/") };

        public EditarLibro()
        {
            InitializeComponent();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("Id"))
                libroId = Convert.ToInt32(query["Id"]);

            if (query.ContainsKey("Titulo"))
                titulo.Text = HttpUtility.UrlDecode(query["Titulo"].ToString());

            if (query.ContainsKey("Autor"))
                autor.Text = HttpUtility.UrlDecode(query["Autor"].ToString());

            if (query.ContainsKey("Genero"))
                genero.Text = HttpUtility.UrlDecode(query["Genero"].ToString());

            if (query.ContainsKey("AnioPublicacion"))
                anioPublicacion.Text = HttpUtility.UrlDecode(query["AnioPublicacion"].ToString());

            if (query.ContainsKey("UrlPortada"))
                urlPortada.Text = HttpUtility.UrlDecode(query["UrlPortada"].ToString());
        }

        private async void ButtonActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(titulo.Text) || string.IsNullOrWhiteSpace(autor.Text) ||
                    string.IsNullOrWhiteSpace(genero.Text) || string.IsNullOrWhiteSpace(anioPublicacion.Text))
                {
                    await DisplayAlert("Error", "Todos los campos excepto la URL son obligatorios", "OK");
                    return;
                }

                if (!int.TryParse(anioPublicacion.Text, out int anioPublicacionInt))
                {
                    await DisplayAlert("Error", "El año de publicación debe ser un número válido", "OK");
                    return;
                }

                var response = await cliente.GetAsync(
                    $"editar-libro?id={libroId}&titulo={Uri.EscapeDataString(titulo.Text)}" +
                    $"&autor={Uri.EscapeDataString(autor.Text)}&genero={Uri.EscapeDataString(genero.Text)}" +
                    $"&anioPublicacion={anioPublicacionInt}&urlPortada={Uri.EscapeDataString(urlPortada.Text)}");

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Éxito", "Libro actualizado correctamente", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Error", $"No se pudo actualizar el libro: {errorContent}", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al actualizar libro: {ex.Message}", "OK");
            }
        }

        private async void ButtonCancelar_Clicked(object sender, EventArgs e)
        {
            bool respuesta = await DisplayAlert("Cancelar",
                "¿Está seguro de que desea cancelar? Se perderán los cambios:", "Si", "No");

            if (respuesta)
            {
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}