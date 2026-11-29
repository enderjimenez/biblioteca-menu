using System.Collections.Generic;
using BibliotecaMen.Models;

namespace BibliotecaMenu.Repositories
{
    public interface IUsuarioRepository
    {
        long Crear(Usuario usuario);
        IReadOnlyList<Usuario> ObtenerTodos();
        Usuario? ObtenerPorId(long id);
        Usuario? ObtenerPorDocumento(string documento);
        bool Actualizar(Usuario usuario);
        bool Eliminar(long id);
        int ContarTotal();
    }
}