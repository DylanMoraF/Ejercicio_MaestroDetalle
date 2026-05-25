using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Ejercicio_MaestroDetalle.Models
{
    public class Categoria
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
