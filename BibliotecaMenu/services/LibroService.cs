using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using BibliotecaMenu.Models;
using BibliotecaMenu.Repositories;

namespace BibliotecaMenu.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _repositorio;

        public LibroService(ILibroRepository repositorio)
        {
            _repositorio = repositorio;
        }

        // 1. Operaciones CRUD con validación y manejo de SqliteException
        public long AgregarLibro(Libro libro)
        {
            ValidarDatosLibro(libro);

            try
            {
                return _repositorio.Crear(libro);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    $"No se puede registrar el libro: ya existe uno con el ISBN '{libro.Isbn}'.", ex);
            }
        }

        public bool ActualizarLibro(Libro libro)
        {
            if (libro.Id <= 0)
                throw new ReglaNegocioException("El ID del libro debe ser mayor a cero.");

            ValidarDatosLibro(libro);

            try
            {
                return _repositorio.Actualizar(libro);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    $"Conflicto de integridad: el ISBN '{libro.Isbn}' ya pertenece a otro libro.", ex);
            }
        }

        public bool EliminarLibro(long id)
        {
            try
            {
                return _repositorio.Eliminar(id);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    "No se puede eliminar el libro porque tiene préstamos registrados en la base de datos.", ex);
            }
        }

        public List<Libro> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos().ToList();
        }

        public Libro? BuscarPorId(long id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        // 2. Búsquedas
        public Libro? BuscarPorIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn)) return null;
            return _repositorio.ObtenerPorIsbn(isbn);
        }

        public List<Libro> BuscarPorTitulo(string titulo)
        {
            return _repositorio.ObtenerTodos()
                .Where(l => l.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Libro> BuscarPorAutor(string autor)
        {
            return _repositorio.ObtenerTodos()
                .Where(l => l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 3. Ordenación
        public List<Libro> OrdenarPorTitulo()
        {
            return _repositorio.ObtenerTodos()
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        // 4. KPIs y estadísticas (Total resuelto vía ExecuteScalar en el repositorio)
        public int ObtenerTotalLibros()
        {
            return _repositorio.ContarTotal();
        }

        public int ObtenerLibrosDisponibles()
        {
            return _repositorio.ObtenerTodos().Count(l => l.Disponible);
        }

        public int ObtenerLibrosPrestados()
        {
            return _repositorio.ObtenerTodos().Count(l => !l.Disponible);
        }

        private static void ValidarDatosLibro(Libro libro)
        {
            if (string.IsNullOrWhiteSpace(libro.Isbn))
                throw new ReglaNegocioException("El ISBN del libro es obligatorio.");
            if (string.IsNullOrWhiteSpace(libro.Titulo))
                throw new ReglaNegocioException("El título del libro es obligatorio.");
            if (string.IsNullOrWhiteSpace(libro.Autor))
                throw new ReglaNegocioException("El autor del libro es obligatorio.");
            if (string.IsNullOrWhiteSpace(libro.Categoria))
                throw new ReglaNegocioException("La categoría del libro es obligatoria.");
        }
    }
}