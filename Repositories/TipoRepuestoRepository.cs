using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class TipoRepuestoRepository
    {
        public async Task<List<TipoRepuesto>> ObtenerTodosAsync()
        {
            var lista = new List<TipoRepuesto>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, nombre FROM tipo_repuesto ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new TipoRepuesto { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
            return lista;
        }

        public async Task<TipoRepuesto?> ObtenerPorIdAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, nombre FROM tipo_repuesto WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return new TipoRepuesto { Id = reader.GetInt32(0), Nombre = reader.GetString(1) };
            return null;
        }

        public async Task<int> InsertarAsync(TipoRepuesto tipo)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "INSERT INTO tipo_repuesto (nombre) VALUES (@nombre) ; SELECT last_insert_rowid()", conn);
            cmd.Parameters.AddWithValue("@nombre", tipo.Nombre);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> ActualizarAsync(TipoRepuesto tipo)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "UPDATE tipo_repuesto SET nombre = @nombre WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@nombre", tipo.Nombre);
            cmd.Parameters.AddWithValue("@id", tipo.Id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> TieneRepuestosAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM repuesto WHERE id_tipo_repuesto = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return (long)(await cmd.ExecuteScalarAsync())! > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM tipo_repuesto WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
