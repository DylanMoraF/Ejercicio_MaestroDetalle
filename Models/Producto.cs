using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Ejercicio_MaestroDetalle.Models
{
    public class Producto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        [Indexed] // Mejora la velocidad de búsqueda
        public int CategoriaId { get; set; } // Esta es la llave foránea lógica
    }
}
