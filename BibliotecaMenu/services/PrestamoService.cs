using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using BibliotecaMenu.Models;
using BibliotecaMenu.Repositories;

namespace BibliotecaMenu.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository _repositorio;

        public PrestamoService(IPrestamoRepository repositorio)
        {
            _repositorio = repositorio;
        }

        // 1. Operaciones CRUD con validación de reglas de negocio y transacciones
        public long AgregarPrestamo(Prestamo prestamo)
        {
            if (prestamo.LibroPrestado == null)
                throw new ReglaNegocioException("Debe especificar un libro válido para el préstamo.");

            if (prestamo.UsuarioLector == null)
                throw new ReglaNegocioException("Debe especificar un usuario lector válido.");

            if (!prestamo.LibroPrestado.Disponible)
                throw new LibroNoDisponibleException(prestamo.LibroPrestado.Titulo);

            if (!prestamo.UsuarioLector.Activo)
                throw new ReglaNegocioException($"El usuario \"{prestamo.UsuarioLector.Nombre}\" se encuentra inactivo.");

            if (prestamo.FechaLimite < prestamo.FechaPrestamo)
                throw new ReglaNegocioException("La fecha límite no puede ser anterior a la fecha del préstamo.");

            try
            {
                return _repositorio.RegistrarPrestamoTransaccional(prestamo);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    "Error de integridad referencial: verifique que el libro y el usuario existan en la base de datos.", ex);
            }
        }

        public bool DevolverPrestamo(long idPrestamo)
        {
            Prestamo? prestamo = _repositorio.ObtenerPorId(idPrestamo);
            if (prestamo == null)
                throw new ReglaNegocioException($"No existe ningún préstamo con el ID #{idPrestamo}.");

            if (prestamo.Estado == EstadoPrestamo.Devuelto)
                throw new ReglaNegocioException($"El préstamo #{idPrestamo} ya fue devuelto previamente.");

            prestamo.FechaDevolucion = DateTime.Now;
            prestamo.Estado = EstadoPrestamo.Devuelto;

            try
            {
                return _repositorio.RegistrarDevolucionTransaccional(prestamo);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    "Error de integridad al procesar la devolución del préstamo.", ex);
            }
        }

        public bool ActualizarPrestamo(Prestamo prestamo)
        {
            try
            {
                return _repositorio.Actualizar(prestamo);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    "No se pudo actualizar el préstamo por una restricción de integridad en los datos.", ex);
            }
        }

        public bool EliminarPrestamo(long id)
        {
            return _repositorio.Eliminar(id);
        }

        public List<Prestamo> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos().ToList();
        }

        public Prestamo? BuscarPorId(long id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        // 2. Búsquedas
        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            var todos = _repositorio.ObtenerTodos();

            return estado switch
            {
                EstadoPrestamo.Vencido => todos
                    .Where(p => p.Estado == EstadoPrestamo.Vencido || p.EstaVencido())
                    .ToList(),
                EstadoPrestamo.Activo => todos
                    .Where(p => p.Estado == EstadoPrestamo.Activo && !p.EstaVencido())
                    .ToList(),
                _ => todos
                    .Where(p => p.Estado == estado)
                    .ToList()
            };
        }

        // 3. Ordenación
        public List<Prestamo> OrdenarPorFechaLimite()
        {
            return _repositorio.ObtenerTodos()
                .OrderBy(p => p.FechaLimite)
                .ToList();
        }

        // 4. KPIs y estadísticas (Total y Activos resueltos vía ExecuteScalar en el repositorio)
        public int ObtenerTotalPrestamos()
        {
            return _repositorio.ContarTotal();
        }

        public int ObtenerPrestamosActivos()
        {
            return _repositorio.ContarActivos();
        }

        public int ObtenerPrestamosVencidos()
        {
            return _repositorio.ObtenerTodos()
                .Count(p => p.Estado == EstadoPrestamo.Vencido || p.EstaVencido());
        }

        public int ObtenerPrestamosDevueltos()
        {
            return _repositorio.ObtenerTodos()
                .Count(p => p.Estado == EstadoPrestamo.Devuelto);
        }

        public double ObtenerPromedioDiasPrestamo()
        {
            var todos = _repositorio.ObtenerTodos();
            if (todos.Count == 0) return 0;
            return todos.Average(p => p.DiasTranscurridos());
        }
    }
}