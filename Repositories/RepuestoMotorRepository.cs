using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class RepuestoMotorRepository
    {
        public async Task<List<RepuestoMotor>> ObtenerTodosAsync()
        {
            var lista = new List<RepuestoMotor>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT id, id_repuesto, id_motor FROM repuesto_motor ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new RepuestoMotor { Id = reader.GetInt32(0), IdRepuesto = reader.GetInt32(1), IdMotor = reader.GetInt32(2) });
            return lista;
        }

        public async Task<List<RepuestoMotor>> ObtenerPorRepuestoAsync(int idRepuesto)
        {
            var lista = new List<RepuestoMotor>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "SELECT id, id_repuesto, id_motor FROM repuesto_motor WHERE id_repuesto = @id", conn);
            cmd.Parameters.AddWithValue("@id", idRepuesto);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(new RepuestoMotor { Id = reader.GetInt32(0), IdRepuesto = reader.GetInt32(1), IdMotor = reader.GetInt32(2) });
            return lista;
        }

        public async Task<int> InsertarAsync(RepuestoMotor rm)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "INSERT INTO repuesto_motor (id_repuesto, id_motor) VALUES (@id_repuesto, @id_motor) ; SELECT last_insert_rowid()", conn);
            cmd.Parameters.AddWithValue("@id_repuesto", rm.IdRepuesto);
            cmd.Parameters.AddWithValue("@id_motor",    rm.IdMotor);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM repuesto_motor WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarPorRepuestoAsync(int idRepuesto)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                "DELETE FROM repuesto_motor WHERE id_repuesto = @id", conn);
            cmd.Parameters.AddWithValue("@id", idRepuesto);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
