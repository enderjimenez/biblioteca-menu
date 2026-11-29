using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using BibliotecaMenu.Data;
using BibliotecaMen.Models;

namespace BibliotecaMenu.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly Database _database;

        public UsuarioRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO usuarios (documento, nombre, correo, activo)
                VALUES ($documento, $nombre, $correo, $activo)
                RETURNING id;
            ";

            command.Parameters.AddWithValue("$documento", usuario.Documento.Trim());
            command.Parameters.AddWithValue("$nombre", usuario.Nombre.Trim());
            command.Parameters.AddWithValue("$correo", usuario.Correo.Trim());
            command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

            long idGenerado = Convert.ToInt64(command.ExecuteScalar());
            usuario.Id = (int)idGenerado;
            return idGenerado;
        }

        public IReadOnlyList<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, documento, nombre, correo, activo
                FROM usuarios
                ORDER BY id ASC;
            ";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapearUsuario(reader));
            }

            return usuarios;
        }

        public Usuario? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, documento, nombre, correo, activo
                FROM usuarios
                WHERE id = $id;
            ";

            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearUsuario(reader);
            }

            return null;
        }

        public Usuario? ObtenerPorDocumento(string documento)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, documento, nombre, correo, activo
                FROM usuarios
                WHERE documento = $documento;
            ";

            command.Parameters.AddWithValue("$documento", documento.Trim());

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearUsuario(reader);
            }

            return null;
        }

        public bool Actualizar(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE usuarios
                SET documento = $documento,
                    nombre = $nombre,
                    correo = $correo,
                    activo = $activo
                WHERE id = $id;
            ";

            command.Parameters.AddWithValue("$id", usuario.Id);
            command.Parameters.AddWithValue("$documento", usuario.Documento.Trim());
            command.Parameters.AddWithValue("$nombre", usuario.Nombre.Trim());
            command.Parameters.AddWithValue("$correo", usuario.Correo.Trim());
            command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                DELETE FROM usuarios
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

            command.CommandText = "SELECT COUNT(*) FROM usuarios;";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Usuario MapearUsuario(SqliteDataReader reader)
        {
            return new Usuario
            {
                Id = reader.GetInt32(0),
                Documento = reader.GetString(1),
                Nombre = reader.GetString(2),
                Correo = reader.GetString(3),
                Activo = reader.GetInt32(4) == 1
            };
        }
    }
}