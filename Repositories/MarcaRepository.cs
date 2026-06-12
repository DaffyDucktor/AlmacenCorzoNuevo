using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class MarcaRepository
    {
        public async Task<List<Marca>> ObtenerTodosAsync()
        {
            var lista = new List<Marca>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, nombre FROM marca ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new Marca { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
            return lista;
        }

        public async Task<Marca?> ObtenerPorIdAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, nombre FROM marca WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return new Marca { Id = reader.GetInt32(0), Nombre = reader.GetString(1) };
            return null;
        }

        public async Task<int> InsertarAsync(Marca marca)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "INSERT INTO marca (nombre) VALUES (@nombre) ; SELECT last_insert_rowid()", conn);
            cmd.Parameters.AddWithValue("@nombre", marca.Nombre);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> ActualizarAsync(Marca marca)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "UPDATE marca SET nombre = @nombre WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@nombre", marca.Nombre);
            cmd.Parameters.AddWithValue("@id", marca.Id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> TieneRepuestosAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM repuesto_marca WHERE id_marca = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return (long)(await cmd.ExecuteScalarAsync())! > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM marca WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
