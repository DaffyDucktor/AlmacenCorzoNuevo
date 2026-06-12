using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class ModeloRepository
    {
        public async Task<List<Modelo>> ObtenerTodosAsync()
        {
            var lista = new List<Modelo>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, nombre FROM modelo ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new Modelo { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
            return lista;
        }

        public async Task<Modelo?> ObtenerPorIdAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, nombre FROM modelo WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return new Modelo { Id = reader.GetInt32(0), Nombre = reader.GetString(1) };
            return null;
        }

        public async Task<int> InsertarAsync(Modelo modelo)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "INSERT INTO modelo (nombre) VALUES (@nombre) ; SELECT last_insert_rowid()", conn);
            cmd.Parameters.AddWithValue("@nombre", modelo.Nombre);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> ActualizarAsync(Modelo modelo)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "UPDATE modelo SET nombre = @nombre WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@nombre", modelo.Nombre);
            cmd.Parameters.AddWithValue("@id", modelo.Id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> TieneRepuestosAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM repuesto_modelo WHERE id_modelo = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return (long)(await cmd.ExecuteScalarAsync())! > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM modelo WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
