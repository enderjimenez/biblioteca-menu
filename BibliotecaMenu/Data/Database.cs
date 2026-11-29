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
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS libros (
                    id INTEGER PRIMARY KEY,
                    isbn TEXT NOT NULL UNIQUE CHECK(length(trim(isbn)) > 0),
                    titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
                    autor TEXT NOT NULL CHECK(length(trim(autor)) > 0),
                    categoria TEXT NOT NULL CHECK(length(trim(categoria)) > 0),
                    disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS usuarios (
                    id INTEGER PRIMARY KEY,
                    documento TEXT NOT NULL UNIQUE CHECK(length(trim(documento)) > 0),
                    nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
                    correo TEXT NOT NULL CHECK(length(trim(correo)) > 0),
                    activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS prestamos (
                    id INTEGER PRIMARY KEY,
                    libro_id INTEGER NOT NULL,
                    usuario_id INTEGER NOT NULL,
                    fecha_prestamo TEXT NOT NULL CHECK(length(trim(fecha_prestamo)) > 0),
                    fecha_limite TEXT NOT NULL CHECK(length(trim(fecha_limite)) > 0),
                    fecha_devolucion TEXT NULL,
                    estado TEXT NOT NULL DEFAULT 'Activo' CHECK(estado IN ('Activo', 'Devuelto', 'Vencido')),
                    FOREIGN KEY (libro_id) REFERENCES libros(id) ON DELETE RESTRICT,
                    FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE RESTRICT
                ) STRICT;
            ";

            command.ExecuteNonQuery();
        }
    }
}