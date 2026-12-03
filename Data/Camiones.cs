using Dapper;
using Microsoft.Data.Sqlite;
using PruebaAppsMoviles_HernandezAngelo.Models;

namespace PruebaAppsMoviles_HernandezAngelo.Data
{
    public class Camiones
    {
        private readonly SqliteConnection sqliteConnection;

        public Camiones(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            sqliteConnection = new SqliteConnection(cadenaConexion);
            sqliteConnection.Open();
            sqliteConnection.Execute("PRAGMA foreign_keys = ON;");

            string sql = @"CREATE TABLE IF NOT EXISTS Camiones (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            CompaniaId INTEGER NOT NULL,
                            Placa TEXT NOT NULL,
                            Marca TEXT NOT NULL,
                            Modelo TEXT NOT NULL,
                            CapacidadToneladas REAL NOT NULL,
                            Conductor TEXT NOT NULL,
                            Estado TEXT NOT NULL,
                            FOREIGN KEY (CompaniaId) REFERENCES Companias(Id) ON DELETE CASCADE
                        );";
            sqliteConnection.Execute(sql);
        }

        public Camion Insertar(Camion camion)
        {
            string sql = @"INSERT INTO Camiones (CompaniaId, Placa, Marca, Modelo, CapacidadToneladas, Conductor, Estado)
                           VALUES (@CompaniaId, @Placa, @Marca, @Modelo, @CapacidadToneladas, @Conductor, @Estado);
                           SELECT last_insert_rowid();";

            camion.Id = sqliteConnection.ExecuteScalar<int>(sql, camion);
            return camion;
        }

        public List<Camion> Leer()
        {
            string sql = "SELECT * FROM Camiones ORDER BY Placa;";
            return sqliteConnection.Query<Camion>(sql).AsList();
        }

        public Camion? LeerPorId(int id)
        {
            string sql = "SELECT * FROM Camiones WHERE Id = @Id;";
            return sqliteConnection.QueryFirstOrDefault<Camion>(sql, new { Id = id });
        }

        public List<Camion> LeerPorCompania(int companiaId)
        {
            string sql = "SELECT * FROM Camiones WHERE CompaniaId = @CompaniaId ORDER BY Placa;";
            return sqliteConnection.Query<Camion>(sql, new { CompaniaId = companiaId }).AsList();
        }

        public bool Actualizar(Camion camion)
        {
            string sql = @"UPDATE Camiones
                           SET CompaniaId = @CompaniaId,
                               Placa = @Placa,
                               Marca = @Marca,
                               Modelo = @Modelo,
                               CapacidadToneladas = @CapacidadToneladas,
                               Conductor = @Conductor,
                               Estado = @Estado
                           WHERE Id = @Id;";

            return sqliteConnection.Execute(sql, camion) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Camiones WHERE Id = @Id;";
            return sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
