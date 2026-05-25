using Ejercicio_MaestroDetalle.Data;
using Ejercicio_MaestroDetalle.Models;


namespace Ejercicio_MaestroDetalle;

public partial class ProductosPage : ContentPage
{
    private DatabaseService _db = new DatabaseService();
    private Categoria _categoriaActual;
    private Producto _productoEnEdicion = null;

    // Modificamos el constructor para recibir la categoría maestra
    public ProductosPage(Categoria categoria)
    {
        InitializeComponent();
        _categoriaActual = categoria;

        // Cambiar el título para saber en qué categoría estamos
        CategoriaTituloLabel.Text = $"Categoría: {_categoriaActual.Nombre}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarProductos();
    }

    private async Task CargarProductos()
    {
        // Consultar a SQLite solo los productos que tengan el ID de esta categoría
        ProductosListView.ItemsSource = await _db.ObtenerProductosPorCategoria(_categoriaActual.Id);
    }

    // --- C (Create) y U (Update) ---
    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreProductoEntry.Text))
        {
            await DisplayAlert("Error", "El nombre es obligatorio", "OK");
            return;
        }

        // Si no estamos editando, creamos uno nuevo
        if (_productoEnEdicion == null)
        {
            _productoEnEdicion = new Producto { CategoriaId = _categoriaActual.Id };
        }

        // Asignamos los valores de las cajas de texto al objeto
        _productoEnEdicion.Nombre = NombreProductoEntry.Text;
        _productoEnEdicion.Precio = decimal.TryParse(PrecioEntry.Text, out decimal precio) ? precio : 0;
        _productoEnEdicion.Stock = int.TryParse(StockEntry.Text, out int stock) ? stock : 0;

        await _db.GuardarProducto(_productoEnEdicion);

        LimpiarFormulario();
        await CargarProductos();
    }


    // --- R (Read - Preparar para editar) ---
    private void OnProductoTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is Producto productoSeleccionado)
        {
            _productoEnEdicion = productoSeleccionado;

            // Llenar las cajas de texto con los datos del producto
            NombreProductoEntry.Text = _productoEnEdicion.Nombre;
            PrecioEntry.Text = _productoEnEdicion.Precio.ToString();
            StockEntry.Text = _productoEnEdicion.Stock.ToString();

            GuardarBtn.Text = "Actualizar Producto";
            CancelarEdicionBtn.IsVisible = true;
        }

        ((ListView)sender).SelectedItem = null;
    }

    // --- D (Delete) ---
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuItem;
        var productoAEliminar = menuItem.CommandParameter as Producto;

        if (productoAEliminar != null)
        {
            bool confirmar = await DisplayAlert("Eliminar", $"¿Seguro que deseas eliminar {productoAEliminar.Nombre}?", "Sí", "No");
            if (confirmar)
            {
                await _db.EliminarProducto(productoAEliminar);
                await CargarProductos();
                LimpiarFormulario(); // Por si estaba seleccionado para edición
            }
        }
    }

    private void OnCancelarClicked(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        _productoEnEdicion = null;
        NombreProductoEntry.Text = string.Empty;
        PrecioEntry.Text = string.Empty;
        StockEntry.Text = string.Empty;
        GuardarBtn.Text = "Guardar Producto";
        CancelarEdicionBtn.IsVisible = false;
    }

    //private async void OnAgregarClicked(object sender, EventArgs e)
    //{
    //    if (!string.IsNullOrWhiteSpace(NombreProductoEntry.Text))
    //    {
    //        var nuevoProducto = new Producto
    //        {
    //            Nombre = NombreProductoEntry.Text,
    //            CategoriaId = _categoriaActual.Id // Asignamos la llave foránea
    //        };

    //        await _db.GuardarProducto(nuevoProducto);
    //        NombreProductoEntry.Text = string.Empty; // Limpiar el campo
    //        await CargarProductos(); // Refrescar la lista
    //    }
    //}
}