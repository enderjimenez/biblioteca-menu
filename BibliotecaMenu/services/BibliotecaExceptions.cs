using System;

namespace BibliotecaMenu.Services
{
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje) : base(mensaje) { }

        public ReglaNegocioException(string mensaje, Exception innerException)
            : base(mensaje, innerException) { }
    }

    public class LibroNoDisponibleException : ReglaNegocioException
    {
        public LibroNoDisponibleException(string tituloLibro)
            : base($"El libro \"{tituloLibro}\" no se encuentra disponible para préstamo.") { }
    }
}