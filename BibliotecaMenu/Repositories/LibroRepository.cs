using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;

namespace BibliotecaMenu.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly Database _database;

        public LibroRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Libro libro)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO libros (isbn, titulo, autor, categoria, disponible)
                VALUES ($isbn, $titulo, $autor, $categoria, $disponible)
                RETURNING id;
            ";

            command.Parameters.AddWithValue("$isbn", libro.Isbn.Trim());
            command.Parameters.AddWithValue("$titulo", libro.Titulo.Trim());
            command.Parameters.AddWithValue("$autor", libro.Autor.Trim());
            command.Parameters.AddWithValue("$categoria", libro.Categoria.Trim());
            command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

            long idGenerado = Convert.ToInt64(command.ExecuteScalar());
            libro.Id = (int)idGenerado;
            return idGenerado;
        }

        public IReadOnlyList<Libro> ObtenerTodos()
        {
            var libros = new List<Libro>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, isbn, titulo, autor, categoria, disponible
                FROM libros
                ORDER BY id ASC;
            ";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapearLibro(reader));
            }

            return libros;
        }

        public Libro? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, isbn, titulo, autor, categoria, disponible
                FROM libros
                WHERE id = $id;
            ";

            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearLibro(reader);
            }

            return null;
        }

        public Libro? ObtenerPorIsbn(string isbn)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, isbn, titulo, autor, categoria, disponible
                FROM libros
                WHERE isbn = $isbn;
            ";

            command.Parameters.AddWithValue("$isbn", isbn.Trim());

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearLibro(reader);
            }

            return null;
        }

        public bool Actualizar(Libro libro)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE libros
                SET isbn = $isbn,
                    titulo = $titulo,
                    autor = $autor,
                    categoria = $categoria,
                    disponible = $disponible
                WHERE id = $id;
            ";

            command.Parameters.AddWithValue("$id", libro.Id);
            command.Parameters.AddWithValue("$isbn", libro.Isbn.Trim());
            command.Parameters.AddWithValue("$titulo", libro.Titulo.Trim());
            command.Parameters.AddWithValue("$autor", libro.Autor.Trim());
            command.Parameters.AddWithValue("$categoria", libro.Categoria.Trim());
            command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                DELETE FROM libros
                WHERE id = $id;
            ";

            command.Parameters.AddWithValue("$id", id);

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public int ContarTotal()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT COUNT(*) FROM libros;";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Método privado de mapeo relacional -> objeto del dominio
        private static Libro MapearLibro(SqliteDataReader reader)
        {
            return new Libro
            {
                Id = reader.GetInt32(0),
                Isbn = reader.GetString(1),
                Titulo = reader.GetString(2),
                Autor = reader.GetString(3),
                Categoria = reader.GetString(4),
                Disponible = reader.GetInt32(5) == 1
            };
        }
    }
}