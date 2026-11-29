using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using BibliotecaMen.Models;
using BibliotecaMenu.Repositories;

namespace BibliotecaMenu.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repositorio;

        public UsuarioService(IUsuarioRepository repositorio)
        {
            _repositorio = repositorio;
        }

        // 1. Operaciones CRUD con validación y manejo de SqliteException
        public long AgregarUsuario(Usuario usuario)
        {
            ValidarDatosUsuario(usuario);

            try
            {
                return _repositorio.Crear(usuario);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    $"No se puede registrar el usuario: ya existe un registro con el documento '{usuario.Documento}'.", ex);
            }
        }

        public bool ActualizarUsuario(Usuario usuario)
        {
            if (usuario.Id <= 0)
                throw new ReglaNegocioException("El ID del usuario debe ser mayor a cero.");

            ValidarDatosUsuario(usuario);

            try
            {
                return _repositorio.Actualizar(usuario);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    $"Conflicto de integridad: el documento '{usuario.Documento}' ya pertenece a otro usuario.", ex);
            }
        }

        public bool EliminarUsuario(long id)
        {
            try
            {
                return _repositorio.Eliminar(id);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ReglaNegocioException(
                    "No se puede eliminar el usuario porque tiene préstamos asociados en la base de datos.", ex);
            }
        }

        public List<Usuario> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos().ToList();
        }

        public Usuario? BuscarPorId(long id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        // 2. Búsquedas
        public Usuario? BuscarPorDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento)) return null;
            return _repositorio.ObtenerPorDocumento(documento);
        }

        public List<Usuario> BuscarPorNombre(string nombre)
        {
            return _repositorio.ObtenerTodos()
                .Where(u => u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 3. Ordenación
        public List<Usuario> OrdenarPorNombre()
        {
            return _repositorio.ObtenerTodos()
                .OrderBy(u => u.Nombre)
                .ToList();
        }

        // 4. KPIs y estadísticas (Total resuelto vía ExecuteScalar en el repositorio)
        public int ObtenerTotalUsuarios()
        {
            return _repositorio.ContarTotal();
        }

        public int ObtenerUsuariosActivos()
        {
            return _repositorio.ObtenerTodos().Count(u => u.Activo);
        }

        public int ObtenerUsuariosInactivos()
        {
            return _repositorio.ObtenerTodos().Count(u => !u.Activo);
        }

        private static void ValidarDatosUsuario(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Documento))
                throw new ReglaNegocioException("El documento del usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new ReglaNegocioException("El nombre del usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(usuario.Correo))
                throw new ReglaNegocioException("El correo electrónico del usuario es obligatorio.");
        }
    }
}