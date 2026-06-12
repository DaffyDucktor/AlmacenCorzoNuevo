using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class MotorRepository
    {
        public async Task<List<Motor>> ObtenerTodosAsync()
        {
            var lista = new List<Motor>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, codigo FROM motor ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new Motor { Id = reader.GetInt32(0), Codigo = reader.GetString(1) });
            return lista;
        }

        public async Task<Motor?> ObtenerPorIdAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("SELECT id, codigo FROM motor WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return new Motor { Id = reader.GetInt32(0), Codigo = reader.GetString(1) };
            return null;
        }

        public async Task<int> InsertarAsync(Motor motor)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "INSERT INTO motor (codigo) VALUES (@codigo) ; SELECT last_insert_rowid()", conn);
            cmd.Parameters.AddWithValue("@codigo", motor.Codigo);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> ActualizarAsync(Motor motor)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "UPDATE motor SET codigo = @codigo WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@codigo", motor.Codigo);
            cmd.Parameters.AddWithValue("@id", motor.Id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> TieneRepuestosAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM repuesto_motor WHERE id_motor = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return (long)(await cmd.ExecuteScalarAsync())! > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM motor WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
