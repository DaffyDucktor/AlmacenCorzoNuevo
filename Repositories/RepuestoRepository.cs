using AlmacenCorzo.Database;
using AlmacenCorzo.Models;
using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Repositories
{
    public class RepuestoRepository
    {
        private static Repuesto MapRow(SqliteDataReader r) => new()
        {
            Id             = r.GetInt32(0),
            CodigoDistro   = r.GetString(1),
            CodigoInterno  = r.GetString(2),
            IdTipoRepuesto = r.GetInt32(3),
            Year           = r.IsDBNull(4) ? null : r.GetString(4),
            Medida         = r.IsDBNull(5) ? string.Empty : r.GetString(5),
            UnidadMedida   = r.IsDBNull(6) ? "cm" : r.GetString(6),
            Cantidad       = r.GetString(7),
            Precio         = r.GetString(8),
            Variacion      = r.IsDBNull(9) ? string.Empty : r.GetString(9),
        };

        private const string SelectCols =
            "id, codigo_distro, codigo_interno, id_tipo_repuesto, year, medida, unidad_medida, cantidad, precio, variacion";

        public async Task<List<Repuesto>> ObtenerTodosAsync()
        {
            var lista = new List<Repuesto>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                $"SELECT {SelectCols} FROM repuesto ORDER BY id", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(MapRow(reader));
            return lista;
        }

        public async Task<Repuesto?> ObtenerPorIdAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                $"SELECT {SelectCols} FROM repuesto WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync()) return MapRow(reader);
            return null;
        }

        public async Task<List<Repuesto>> BuscarPorCodigoAsync(string codigo)
        {
            var lista = new List<Repuesto>();
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand(
                $"SELECT {SelectCols} FROM repuesto " +
                "WHERE codigo_distro LIKE @q OR codigo_interno LIKE @q ORDER BY id", conn);
            cmd.Parameters.AddWithValue("@q", $"%{codigo}%");
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(MapRow(reader));
            return lista;
        }

        public async Task<int> InsertarAsync(Repuesto r)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("""
                INSERT INTO repuesto
                    (codigo_distro, codigo_interno, id_tipo_repuesto, year, medida, unidad_medida, cantidad, precio, variacion)
                VALUES
                    (@cod_distro, @cod_interno, @id_tipo, @year, @medida, @unidad, @cantidad, @precio, @variacion)
                RETURNING id
                """, conn);
            cmd.Parameters.AddWithValue("@cod_distro", r.CodigoDistro);
            cmd.Parameters.AddWithValue("@cod_interno", r.CodigoInterno);
            cmd.Parameters.AddWithValue("@id_tipo",     r.IdTipoRepuesto);
            cmd.Parameters.AddWithValue("@year",        (object?)r.Year ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@medida",      (object?)r.Medida ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@unidad",      r.UnidadMedida);
            cmd.Parameters.AddWithValue("@cantidad",    r.Cantidad);
            cmd.Parameters.AddWithValue("@precio",      r.Precio);
            cmd.Parameters.AddWithValue("@variacion",   r.Variacion);
            return (int)(long)(await cmd.ExecuteScalarAsync())!;
        }

        public async Task<bool> ActualizarAsync(Repuesto r)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("""
                UPDATE repuesto SET
                    codigo_distro    = @cod_distro,
                    codigo_interno   = @cod_interno,
                    id_tipo_repuesto = @id_tipo,
                    year             = @year,
                    medida           = @medida,
                    unidad_medida    = @unidad,
                    cantidad         = @cantidad,
                    precio           = @precio,
                    variacion        = @variacion
                WHERE id = @id
                """, conn);
            cmd.Parameters.AddWithValue("@cod_distro", r.CodigoDistro);
            cmd.Parameters.AddWithValue("@cod_interno", r.CodigoInterno);
            cmd.Parameters.AddWithValue("@id_tipo",     r.IdTipoRepuesto);
            cmd.Parameters.AddWithValue("@year",        (object?)r.Year ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@medida",      r.Medida);
            cmd.Parameters.AddWithValue("@unidad",      r.UnidadMedida);
            cmd.Parameters.AddWithValue("@cantidad",    r.Cantidad);
            cmd.Parameters.AddWithValue("@precio",      r.Precio);
            cmd.Parameters.AddWithValue("@variacion",   r.Variacion);
            cmd.Parameters.AddWithValue("@id",          r.Id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var conn = ConexionDB.ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = new SqliteCommand("DELETE FROM repuesto WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
