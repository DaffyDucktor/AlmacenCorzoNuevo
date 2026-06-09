using Microsoft.Data.Sqlite;

namespace AlmacenCorzo.Database
{
    public static class ConexionDB
    {
        private static readonly string DbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AlmacenCorzo",
            "almacen_corzo.db");

        private static readonly string CadenaConexion = $"Data Source={DbPath}";

        public static SqliteConnection ObtenerConexion() => new(CadenaConexion);

        public static async Task InicializarAsync()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
            await using var conn = ObtenerConexion();
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                CREATE TABLE IF NOT EXISTS tipo_repuesto (
                    id      INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre  TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS repuesto (
                    id               INTEGER PRIMARY KEY AUTOINCREMENT,
                    codigo_distro    TEXT NOT NULL,
                    codigo_interno   TEXT NOT NULL,
                    id_tipo_repuesto INTEGER NOT NULL,
                    year             TEXT,
                    medida           TEXT,
                    unidad_medida    TEXT NOT NULL DEFAULT 'cm',
                    cantidad         TEXT NOT NULL,
                    precio           TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS marca (
                    id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS modelo (
                    id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS motor (
                    id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    codigo TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS repuesto_marca (
                    id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_repuesto INTEGER NOT NULL,
                    id_marca    INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS repuesto_modelo (
                    id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_repuesto INTEGER NOT NULL,
                    id_modelo   INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS repuesto_motor (
                    id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_repuesto INTEGER NOT NULL,
                    id_motor    INTEGER NOT NULL
                );
                """;
            await cmd.ExecuteNonQueryAsync();

            // Migración: agregar unidad_medida si no existe (para DBs previas)
            try
            {
                cmd.CommandText = "ALTER TABLE repuesto ADD COLUMN unidad_medida TEXT NOT NULL DEFAULT 'cm'";
                await cmd.ExecuteNonQueryAsync();
            }
            catch { /* columna ya existe */ }
        }
    }
}
