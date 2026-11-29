using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using BibliotecaMen.Models;

namespace BibliotecaMenu.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly Database _database;

        public PrestamoRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES ($libroId, $usuarioId, $fechaPrestamo, $fechaLimite, $fechaDevolucion, $estado)
                RETURNING id;
            ";

            command.Parameters.AddWithValue("$libroId", prestamo.LibroPrestado.Id);
            command.Parameters.AddWithValue("$usuarioId", prestamo.UsuarioLector.Id);
            command.Parameters.AddWithValue("$fechaPrestamo", prestamo.FechaPrestamo.ToString("o"));
            command.Parameters.AddWithValue("$fechaLimite", prestamo.FechaLimite.ToString("o"));
            command.Parameters.AddWithValue(
                "$fechaDevolucion",
                prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("o") : DBNull.Value
            );
            command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

            long idGenerado = Convert.ToInt64(command.ExecuteScalar());
            prestamo.Id = (int)idGenerado;
            return idGenerado;
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            var prestamos = new List<Prestamo>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    p.id,
                    p.fecha_prestamo,
                    p.fecha_limite,
                    p.fecha_devolucion,
                    p.estado,
                    l.id,
                    l.isbn,
                    l.titulo,
                    l.autor,
                    l.categoria,
                    l.disponible,
                    u.id,
                    u.documento,
                    u.nombre,
                    u.correo,
                    u.activo
                FROM prestamos p
                INNER JOIN libros l ON p.libro_id = l.id
                INNER JOIN usuarios u ON p.usuario_id = u.id
                ORDER BY p.id ASC;
            ";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }

            return prestamos;
        }

        public Prestamo? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    p.id,
                    p.fecha_prestamo,
                    p.fecha_limite,
                    p.fecha_devolucion,
                    p.estado,
                    l.id,
                    l.isbn,
                    l.titulo,
                    l.autor,
                    l.categoria,
                    l.disponible,
                    u.id,
                    u.documento,
                    u.nombre,
                    u.correo,
                    u.activo
                FROM prestamos p
                INNER JOIN libros l ON p.libro_id = l.id
                INNER JOIN usuarios u ON p.usuario_id = u.id
                WHERE p.id = $id;
            ";

            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearPrestamo(reader);
            }

            return null;
        }

        public bool Actualizar(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE prestamos
                SET libro_id = $libroId,
                    usuario_id = $usuarioId,
                    fecha_prestamo = $fechaPrestamo,
                    fecha_limite = $fechaLimite,
                    fecha_devolucion = $fechaDevolucion,
                    estado = $estado
                WHERE id = $id;
            ";

            command.Parameters.AddWithValue("$id", prestamo.Id);
            command.Parameters.AddWithValue("$libroId", prestamo.LibroPrestado.Id);
            command.Parameters.AddWithValue("$usuarioId", prestamo.UsuarioLector.Id);
            command.Parameters.AddWithValue("$fechaPrestamo", prestamo.FechaPrestamo.ToString("o"));
            command.Parameters.AddWithValue("$fechaLimite", prestamo.FechaLimite.ToString("o"));
            command.Parameters.AddWithValue(
                "$fechaDevolucion",
                prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("o") : DBNull.Value
            );
            command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                DELETE FROM prestamos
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

            command.CommandText = "SELECT COUNT(*) FROM prestamos;";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarActivos()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo';";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Prestamo MapearPrestamo(SqliteDataReader reader)
        {
            var libro = new Libro
            {
                Id = reader.GetInt32(5),
                Isbn = reader.GetString(6),
                Titulo = reader.GetString(7),
                Autor = reader.GetString(8),
                Categoria = reader.GetString(9),
                Disponible = reader.GetInt32(10) == 1
            };

            var usuario = new Usuario
            {
                Id = reader.GetInt32(11),
                Documento = reader.GetString(12),
                Nombre = reader.GetString(13),
                Correo = reader.GetString(14),
                Activo = reader.GetInt32(15) == 1
            };

            return new Prestamo
            {
                Id = reader.GetInt32(0),
                FechaPrestamo = DateTime.Parse(reader.GetString(1), null, DateTimeStyles.RoundtripKind),
                FechaLimite = DateTime.Parse(reader.GetString(2), null, DateTimeStyles.RoundtripKind),
                FechaDevolucion = reader.IsDBNull(3)
                    ? null
                    : DateTime.Parse(reader.GetString(3), null, DateTimeStyles.RoundtripKind),
                Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(4)),
                LibroPrestado = libro,
                UsuarioLector = usuario
            };
        }
    }
}