using Dapper;
using Microsoft.Data.Sqlite;
using PruebaAppsMoviles_HernandezAngelo.Models;

namespace PruebaAppsMoviles_HernandezAngelo.Data
{
    public class Companias
    {
        private readonly SqliteConnection sqliteConnection;

        public Companias(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            sqliteConnection = new SqliteConnection(cadenaConexion);
            sqliteConnection.Open();
            sqliteConnection.Execute("PRAGMA foreign_keys = ON;");

            string sql = @"CREATE TABLE IF NOT EXISTS Companias (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Ruc TEXT NOT NULL,
                            Telefono TEXT NOT NULL,
                            Ciudad TEXT NOT NULL
                        );";
            sqliteConnection.Execute(sql);
        }

        public Compania Insertar(Compania compania)
        {
            string sql = @"INSERT INTO Companias (Nombre, Ruc, Telefono, Ciudad)
                           VALUES (@Nombre, @Ruc, @Telefono, @Ciudad);
                           SELECT last_insert_rowid();";

            compania.Id = sqliteConnection.ExecuteScalar<int>(sql, compania);
            return compania;
        }

        public List<Compania> Leer()
        {
            string sql = "SELECT * FROM Companias ORDER BY Nombre;";
            return sqliteConnection.Query<Compania>(sql).AsList();
        }

        public Compania? LeerPorId(int id)
        {
            string sql = "SELECT * FROM Companias WHERE Id = @Id;";
            return sqliteConnection.QueryFirstOrDefault<Compania>(sql, new { Id = id });
        }

        public List<Compania> BuscarPorNombre(string nombre)
        {
            string sql = "SELECT * FROM Companias WHERE Nombre LIKE @Nombre ORDER BY Nombre;";
            return sqliteConnection.Query<Compania>(sql, new { Nombre = $"%{nombre}%" }).AsList();
        }

        public bool Actualizar(Compania compania)
        {
            string sql = @"UPDATE Companias
                           SET Nombre = @Nombre,
                               Ruc = @Ruc,
                               Telefono = @Telefono,
                               Ciudad = @Ciudad
                           WHERE Id = @Id;";

            return sqliteConnection.Execute(sql, compania) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Companias WHERE Id = @Id;";
            return sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
