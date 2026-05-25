using Ejercicio_MaestroDetalle.Data;
using Ejercicio_MaestroDetalle.Models;

namespace Ejercicio_MaestroDetalle;

public partial class CategoriasPage : ContentPage
{
    private DatabaseService _db = new DatabaseService();
    public CategoriasPage()
	{
		InitializeComponent();
	}
    // Se ejecuta cada vez que la página aparece en pantalla
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarCategorias();
    }

    private async Task CargarCategorias()
    {
        CategoriasListView.ItemsSource = await _db.ObtenerCategorias();
    }

    private async void OnAgregarClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(NombreCategoriaEntry.Text))
        {
            await _db.GuardarCategoria(new Categoria { Nombre = NombreCategoriaEntry.Text });
            NombreCategoriaEntry.Text = string.Empty; // Limpiar el campo
            await CargarCategorias(); // Refrescar la lista
        }
    }

    private async void OnCategoriaTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is Categoria categoriaSeleccionada)
        {
            // Navegar a la página de detalle, enviando la categoría seleccionada
            await Navigation.PushAsync(new ProductosPage(categoriaSeleccionada));
        }

        // Quitar la selección visual del elemento en la lista
        ((ListView)sender).SelectedItem = null;
    }
}