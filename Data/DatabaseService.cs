using Ejercicio_MaestroDetalle.Models;
using SQLite;
using System;

namespace Ejercicio_MaestroDetalle.Data
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _db;

        // Inicializa la conexión y crea las tablas si no existen
        public async Task Init()
        {
            if (_db != null) return;

            // Ruta multiplataforma segura para guardar la base de datos
            SQLitePCL.Batteries_V2.Init();

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "bdmaestroDetalle.db3");
            _db = new SQLiteAsyncConnection(databasePath);

            await _db.CreateTableAsync<Categoria>();
            await _db.CreateTableAsync<Producto>();
        }

        // --- MÉTODOS PARA EL MAESTRO (Categoría) ---
        public async Task<int> GuardarCategoria(Categoria categoria)
        {
            await Init();
            return await _db.InsertAsync(categoria);
        }

        public async Task<List<Categoria>> ObtenerCategorias()
        {
            await Init();
            return await _db.Table<Categoria>().ToListAsync();
        }

        // --- MÉTODOS PARA EL DETALLE (Producto) ---
        public async Task<int> GuardarProducto(Producto producto)
        {
            await Init();
            if (producto.Id != 0)
            {
                return await _db.UpdateAsync(producto); // Actualizar
            }
            else
            {
                return await _db.InsertAsync(producto); // Crear
            }
        }

        public async Task<List<Producto>> ObtenerProductosPorCategoria(int categoriaId)
        {
            await Init();
            return await _db.Table<Producto>().Where(p => p.CategoriaId == categoriaId).ToListAsync();
        }

        public async Task<int> EliminarProducto(Producto producto)
        {
            await Init();
            return await _db.DeleteAsync(producto);
        }
    }
}