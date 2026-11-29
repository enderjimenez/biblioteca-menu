using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BibliotecaMenu.Data
{
    public class Database
    {
        private readonly string _connectionString;
        public string DbPath { get; }

        public Database()
        {
            // Obtiene la ruta local de datos del usuario (~/.local/share en Linux)
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(appDataPath, "BibliotecaMenu");
            Directory.CreateDirectory(appFolder);

            DbPath = Path.Combine(appFolder, "biblioteca.db");

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = DbPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            };

            _connectionString = builder.ToString();
        }

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public void Initialize()
        {
            // La creación de tablas se implementará en la rama feature/database-schema
        }
    }
}