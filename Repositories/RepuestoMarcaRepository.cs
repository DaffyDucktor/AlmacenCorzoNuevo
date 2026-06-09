using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class RepuestoMarcaRepository
    {
        public async Task<List<RepuestoMarca>> ObtenerTodosAsync()
        {
            var lista = new List<RepuestoMarca>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT id, id_repuesto, id_marca FROM repuesto_marca ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new RepuestoMarca { Id = reader.GetInt32(0), IdRepuesto = reader.GetInt32(1), IdMarca = reader.GetInt32(2) });
            return lista;
        }

        public async Task<List<RepuestoMarca>> ObtenerPorRepuestoAsync(int idRepuesto)
        {
            var lista = new List<RepuestoMarca>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT id, id_repuesto, id_marca FROM repuesto_marca WHERE id_repuesto = @id", conn);
            cmd.Parameters.AddWithValue("@id", idRepuesto);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new RepuestoMarca { Id = reader.GetInt32(0), IdRepuesto = reader.GetInt32(1), IdMarca = reader.GetInt32(2) });
            return lista;
        }

        public async Task<int> InsertarAsync(RepuestoMarca rm)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "INSERT INTO repuesto_marca (id_repuesto, id_marca) VALUES (@id_repuesto, @id_marca) ; SELECT last_insert_rowid()", conn);
            cmd.Parameters.AddWithValue("@id_repuesto", rm.IdRepuesto);
            cmd.Parameters.AddWithValue("@id_marca",    rm.IdMarca);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM repuesto_marca WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarPorRepuestoAsync(int idRepuesto)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "DELETE FROM repuesto_marca WHERE id_repuesto = @id", conn);
            cmd.Parameters.AddWithValue("@id", idRepuesto);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
