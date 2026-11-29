using System.Collections.Generic;
using BibliotecaMenu.Models;

namespace BibliotecaMenu.Repositories
{
    public interface IPrestamoRepository
    {
        long Crear(Prestamo prestamo);
        long RegistrarPrestamoTransaccional(Prestamo prestamo);
        bool RegistrarDevolucionTransaccional(Prestamo prestamo);
        IReadOnlyList<Prestamo> ObtenerTodos();
        Prestamo? ObtenerPorId(long id);
        bool Actualizar(Prestamo prestamo);
        bool Eliminar(long id);
        int ContarTotal();
        int ContarActivos();
    }
}