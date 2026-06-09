using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class RepuestoModeloRepository
    {
        public async Task<List<RepuestoModelo>> ObtenerTodosAsync()
        {
            var lista = new List<RepuestoModelo>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT id, id_repuesto, id_modelo FROM repuesto_modelo ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new RepuestoModelo { Id = reader.GetInt32(0), IdRepuesto = reader.GetInt32(1), IdModelo = reader.GetInt32(2) });
            return lista;
        }

        public async Task<List<RepuestoModelo>> ObtenerPorRepuestoAsync(int idRepuesto)
        {
            var lista = new List<RepuestoModelo>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT id, id_repuesto, id_modelo FROM repuesto_modelo WHERE id_repuesto = @id", conn);
            cmd.Parameters.AddWithValue("@id", idRepuesto);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new RepuestoModelo { Id = reader.GetInt32(0), IdRepuesto = reader.GetInt32(1), IdModelo = reader.GetInt32(2) });
            return lista;
        }

        public async Task<int> InsertarAsync(RepuestoModelo rm)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "INSERT INTO repuesto_modelo (id_repuesto, id_modelo) VALUES (@id_repuesto, @id_modelo) ; SELECT last_insert_rowid()", conn);
            cmd.Parameters.AddWithValue("@id_repuesto", rm.IdRepuesto);
            cmd.Parameters.AddWithValue("@id_modelo",   rm.IdModelo);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM repuesto_modelo WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarPorRepuestoAsync(int idRepuesto)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "DELETE FROM repuesto_modelo WHERE id_repuesto = @id", conn);
            cmd.Parameters.AddWithValue("@id", idRepuesto);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
