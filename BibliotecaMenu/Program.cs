using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using BibliotecaMen.Models;
using BibliotecaMenu.Repositories;
using BibliotecaMenu.Services;

namespace BibliotecaMenu
{
    internal class Program
    {
        static Database database = null!;
        static LibroService libroService = null!;
        static UsuarioService usuarioService = null!;
        static PrestamoService prestamoService = null!;

        static void Main(string[] args)
        {
            try
            {
                database = new Database();
                database.Initialize();

                ILibroRepository libroRepo = new LibroRepository(database);
                IUsuarioRepository usuarioRepo = new UsuarioRepository(database);
                IPrestamoRepository prestamoRepo = new PrestamoRepository(database);

                libroService = new LibroService(libroRepo);
                usuarioService = new UsuarioService(usuarioRepo);
                prestamoService = new PrestamoService(prestamoRepo);
            }
            catch (SqliteException ex)
            {
                Console.WriteLine($"Error crítico al inicializar SQLite (Código {ex.SqliteErrorCode}): {ex.Message}");
                return;
            }

            bool ejecutando = true;
            while (ejecutando)
            {
                Console.Clear();
                Console.WriteLine("=======================================================");
                Console.WriteLine("     SISTEMA DE GESTIÓN DE BIBLIOTECA (SQLite + POO)   ");
                Console.WriteLine("=======================================================");
                Console.WriteLine($"BD: {database.DbPath}");
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("1. Gestión de Libros");
                Console.WriteLine("2. Gestión de Usuarios");
                Console.WriteLine("3. Gestión de Préstamos y Devoluciones");
                Console.WriteLine("4. Reportes y KPIs del Sistema");
                Console.WriteLine("0. Salir");
                Console.WriteLine("-------------------------------------------------------");
                Console.Write("Seleccione una opción: ");

                string? opcion = Console.ReadLine();

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            MenuLibros();
                            break;
                        case "2":
                            MenuUsuarios();
                            break;
                        case "3":
                            MenuPrestamos();
                            break;
                        case "4":
                            MostrarKpisGenerales();
                            break;
                        case "0":
                            ejecutando = false;
                            Console.WriteLine("\nSaliendo del sistema...");
                            break;
                        default:
                            Console.WriteLine("\nOpción no válida.");
                            Pausar();
                            break;
                    }
                }
                catch (ReglaNegocioException ex)
                {
                    Console.WriteLine($"\n[Validación]: {ex.Message}");
                    Pausar();
                }
                catch (SqliteException ex)
                {
                    Console.WriteLine($"\n[Error SQLite #{ex.SqliteErrorCode}]: {ex.Message}");
                    Pausar();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error inesperado]: {ex.Message}");
                    Pausar();
                }
            }
        }

        // =======================================================
        // SUBMENÚ 1: LIBROS
        // =======================================================
        static void MenuLibros()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE LIBROS ===");
                Console.WriteLine("1. Registrar nuevo libro");
                Console.WriteLine("2. Listar todos los libros");
                Console.WriteLine("3. Listar libros ordenados por título");
                Console.WriteLine("4. Buscar libro por ISBN");
                Console.WriteLine("5. Buscar libros por título o autor");
                Console.WriteLine("6. Actualizar datos de un libro");
                Console.WriteLine("7. Eliminar libro por ID");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("\nSeleccione una opción: ");

                try
                {
                    switch (Console.ReadLine())
                    {
                        case "1":
                            RegistrarLibro();
                            break;
                        case "2":
                            MostrarListaLibros(libroService.ObtenerTodos(), "LISTADO DE LIBROS");
                            break;
                        case "3":
                            MostrarListaLibros(libroService.OrdenarPorTitulo(), "LIBROS ORDENADOS POR TÍTULO");
                            break;
                        case "4":
                            Console.Write("\nIngrese ISBN a buscar: ");
                            string isbn = Console.ReadLine() ?? "";
                            Libro? encontrado = libroService.BuscarPorIsbn(isbn);
                            Console.WriteLine(encontrado != null ? $"\n{encontrado.DetalleCompleto()}" : "\nLibro no encontrado.");
                            Pausar();
                            break;
                        case "5":
                            Console.Write("\nIngrese término de búsqueda (título o autor): ");
                            string texto = Console.ReadLine() ?? "";
                            var porTitulo = libroService.BuscarPorTitulo(texto);
                            var porAutor = libroService.BuscarPorAutor(texto);
                            var combinados = porTitulo.GroupBy(l => l.Id).Select(g => g.First())
                                .Concat(porAutor.Where(a => !porTitulo.Any(t => t.Id == a.Id)))
                                .ToList();
                            MostrarListaLibros(combinados, $"RESULTADOS PARA '{texto}'");
                            break;
                        case "6":
                            ActualizarLibroMenu();
                            break;
                        case "7":
                            Console.Write("\nIngrese ID del libro a eliminar: ");
                            if (long.TryParse(Console.ReadLine(), out long idEliminar))
                            {
                                bool eliminado = libroService.EliminarLibro(idEliminar);
                                Console.WriteLine(eliminado ? "Libro eliminado correctamente." : "No se encontró un libro con ese ID.");
                            }
                            else
                            {
                                Console.WriteLine("ID inválido.");
                            }
                            Pausar();
                            break;
                        case "0":
                            volver = true;
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            Pausar();
                            break;
                    }
                }
                catch (ReglaNegocioException ex)
                {
                    Console.WriteLine($"\n[Aviso]: {ex.Message}");
                    Pausar();
                }
            }
        }

        static void RegistrarLibro()
        {
            Console.WriteLine("\n--- REGISTRAR LIBRO ---");
            Console.Write("ISBN: ");
            string isbn = Console.ReadLine() ?? "";
            Console.Write("Título: ");
            string titulo = Console.ReadLine() ?? "";
            Console.Write("Autor: ");
            string autor = Console.ReadLine() ?? "";
            Console.Write("Categoría: ");
            string categoria = Console.ReadLine() ?? "";

            Libro nuevo = new Libro(0, isbn, titulo, autor, categoria, true);
            long idGenerado = libroService.AgregarLibro(nuevo);
            Console.WriteLine($"\nLibro registrado exitosamente en SQLite con ID #{idGenerado}.");
            Pausar();
        }

        static void ActualizarLibroMenu()
        {
            Console.Write("\nIngrese ID del libro a actualizar: ");
            if (!long.TryParse(Console.ReadLine(), out long id))
            {
                Console.WriteLine("ID inválido.");
                Pausar();
                return;
            }

            Libro? libro = libroService.BuscarPorId(id);
            if (libro == null)
            {
                Console.WriteLine("Libro no encontrado.");
                Pausar();
                return;
            }

            Console.Write($"Nuevo ISBN ({libro.Isbn}): ");
            string isbn = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(isbn)) libro.Isbn = isbn;

            Console.Write($"Nuevo título ({libro.Titulo}): ");
            string titulo = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(titulo)) libro.Titulo = titulo;

            Console.Write($"Nuevo autor ({libro.Autor}): ");
            string autor = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(autor)) libro.Autor = autor;

            Console.Write($"Nueva categoría ({libro.Categoria}): ");
            string categoria = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(categoria)) libro.Categoria = categoria;

            bool actualizado = libroService.ActualizarLibro(libro);
            Console.WriteLine(actualizado ? "\nLibro actualizado en SQLite." : "\nNo se pudo actualizar el libro.");
            Pausar();
        }

        static void MostrarListaLibros(List<Libro> lista, string tituloEncabezado)
        {
            Console.WriteLine($"\n--- {tituloEncabezado} ({lista.Count}) ---");
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay libros para mostrar.");
            }
            else
            {
                foreach (var libro in lista)
                {
                    Console.WriteLine($"  * {libro.ResumenCorto()}");
                }
            }
            Pausar();
        }

        // =======================================================
        // SUBMENÚ 2: USUARIOS
        // =======================================================
        static void MenuUsuarios()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE USUARIOS ===");
                Console.WriteLine("1. Registrar nuevo usuario");
                Console.WriteLine("2. Listar todos los usuarios");
                Console.WriteLine("3. Listar usuarios ordenados por nombre");
                Console.WriteLine("4. Buscar usuario por documento");
                Console.WriteLine("5. Buscar usuarios por nombre");
                Console.WriteLine("6. Actualizar datos o estado de un usuario");
                Console.WriteLine("7. Eliminar usuario por ID");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("\nSeleccione una opción: ");

                try
                {
                    switch (Console.ReadLine())
                    {
                        case "1":
                            RegistrarUsuario();
                            break;
                        case "2":
                            MostrarListaUsuarios(usuarioService.ObtenerTodos(), "LISTADO DE USUARIOS");
                            break;
                        case "3":
                            MostrarListaUsuarios(usuarioService.OrdenarPorNombre(), "USUARIOS ORDENADOS POR NOMBRE");
                            break;
                        case "4":
                            Console.Write("\nIngrese documento a buscar: ");
                            string doc = Console.ReadLine() ?? "";
                            Usuario? encontrado = usuarioService.BuscarPorDocumento(doc);
                            Console.WriteLine(encontrado != null ? $"\n{encontrado.DetalleCompleto()}" : "\nUsuario no encontrado.");
                            Pausar();
                            break;
                        case "5":
                            Console.Write("\nIngrese nombre a buscar: ");
                            string nombre = Console.ReadLine() ?? "";
                            MostrarListaUsuarios(usuarioService.BuscarPorNombre(nombre), $"RESULTADOS PARA '{nombre}'");
                            break;
                        case "6":
                            ActualizarUsuarioMenu();
                            break;
                        case "7":
                            Console.Write("\nIngrese ID del usuario a eliminar: ");
                            if (long.TryParse(Console.ReadLine(), out long idEliminar))
                            {
                                bool eliminado = usuarioService.EliminarUsuario(idEliminar);
                                Console.WriteLine(eliminado ? "Usuario eliminado correctamente." : "No se encontró un usuario con ese ID.");
                            }
                            else
                            {
                                Console.WriteLine("ID inválido.");
                            }
                            Pausar();
                            break;
                        case "0":
                            volver = true;
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            Pausar();
                            break;
                    }
                }
                catch (ReglaNegocioException ex)
                {
                    Console.WriteLine($"\n[Aviso]: {ex.Message}");
                    Pausar();
                }
            }
        }

        static void RegistrarUsuario()
        {
            Console.WriteLine("\n--- REGISTRAR USUARIO ---");
            Console.Write("Documento: ");
            string documento = Console.ReadLine() ?? "";
            Console.Write("Nombre completo: ");
            string nombre = Console.ReadLine() ?? "";
            Console.Write("Correo electrónico: ");
            string correo = Console.ReadLine() ?? "";

            Usuario nuevo = new Usuario(0, documento, nombre, correo, true);
            long idGenerado = usuarioService.AgregarUsuario(nuevo);
            Console.WriteLine($"\nUsuario registrado exitosamente en SQLite con ID #{idGenerado}.");
            Pausar();
        }

        static void ActualizarUsuarioMenu()
        {
            Console.Write("\nIngrese ID del usuario a actualizar: ");
            if (!long.TryParse(Console.ReadLine(), out long id))
            {
                Console.WriteLine("ID inválido.");
                Pausar();
                return;
            }

            Usuario? usuario = usuarioService.BuscarPorId(id);
            if (usuario == null)
            {
                Console.WriteLine("Usuario no encontrado.");
                Pausar();
                return;
            }

            Console.Write($"Nuevo documento ({usuario.Documento}): ");
            string doc = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(doc)) usuario.Documento = doc;

            Console.Write($"Nuevo nombre ({usuario.Nombre}): ");
            string nombre = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(nombre)) usuario.Nombre = nombre;

            Console.Write($"Nuevo correo ({usuario.Correo}): ");
            string correo = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(correo)) usuario.Correo = correo;

            Console.Write($"¿Usuario activo? (S/N - actual: {(usuario.Activo ? "S" : "N")}): ");
            string estadoStr = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (estadoStr == "S") usuario.Activo = true;
            else if (estadoStr == "N") usuario.Activo = false;

            bool actualizado = usuarioService.ActualizarUsuario(usuario);
            Console.WriteLine(actualizado ? "\nUsuario actualizado en SQLite." : "\nNo se pudo actualizar el usuario.");
            Pausar();
        }

        static void MostrarListaUsuarios(List<Usuario> lista, string tituloEncabezado)
        {
            Console.WriteLine($"\n--- {tituloEncabezado} ({lista.Count}) ---");
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay usuarios para mostrar.");
            }
            else
            {
                foreach (var usuario in lista)
                {
                    Console.WriteLine($"  * {usuario.ResumenCorto()}");
                }
            }
            Pausar();
        }

        // =======================================================
        // SUBMENÚ 3: PRÉSTAMOS Y DEVOLUCIONES
        // =======================================================
        static void MenuPrestamos()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE PRÉSTAMOS Y DEVOLUCIONES ===");
                Console.WriteLine("1. Registrar nuevo préstamo");
                Console.WriteLine("2. Registrar devolución de libro");
                Console.WriteLine("3. Listar todos los préstamos");
                Console.WriteLine("4. Listar préstamos ordenados por fecha límite");
                Console.WriteLine("5. Buscar préstamo por ID");
                Console.WriteLine("6. Filtrar préstamos por estado");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("\nSeleccione una opción: ");

                try
                {
                    switch (Console.ReadLine())
                    {
                        case "1":
                            RegistrarPrestamo();
                            break;
                        case "2":
                            RegistrarDevolucion();
                            break;
                        case "3":
                            MostrarListaPrestamos(prestamoService.ObtenerTodos(), "LISTADO DE PRÉSTAMOS");
                            break;
                        case "4":
                            MostrarListaPrestamos(prestamoService.OrdenarPorFechaLimite(), "PRÉSTAMOS ORDENADOS POR FECHA LÍMITE");
                            break;
                        case "5":
                            Console.Write("\nIngrese ID del préstamo: ");
                            if (long.TryParse(Console.ReadLine(), out long idBuscar))
                            {
                                Prestamo? p = prestamoService.BuscarPorId(idBuscar);
                                Console.WriteLine(p != null ? $"\n{p.DetalleCompleto()}" : "\nPréstamo no encontrado.");
                            }
                            else
                            {
                                Console.WriteLine("ID inválido.");
                            }
                            Pausar();
                            break;
                        case "6":
                            FiltrarPrestamosPorEstado();
                            break;
                        case "0":
                            volver = true;
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            Pausar();
                            break;
                    }
                }
                catch (ReglaNegocioException ex)
                {
                    Console.WriteLine($"\n[Aviso]: {ex.Message}");
                    Pausar();
                }
            }
        }

        static void RegistrarPrestamo()
        {
            Console.WriteLine("\n--- REGISTRAR PRÉSTAMO ---");
            Console.Write("ID del libro a prestar: ");
            if (!long.TryParse(Console.ReadLine(), out long idLibro))
            {
                Console.WriteLine("ID de libro inválido.");
                Pausar();
                return;
            }

            Libro? libro = libroService.BuscarPorId(idLibro);
            if (libro == null)
            {
                Console.WriteLine("El libro no existe en la base de datos.");
                Pausar();
                return;
            }

            Console.Write("Documento del usuario lector: ");
            string docUsuario = Console.ReadLine() ?? "";
            Usuario? usuario = usuarioService.BuscarPorDocumento(docUsuario);
            if (usuario == null)
            {
                Console.WriteLine("El usuario no existe en la base de datos.");
                Pausar();
                return;
            }

            Console.Write("Días de plazo para devolución (ej. 7): ");
            if (!int.TryParse(Console.ReadLine(), out int diasPlazo) || diasPlazo <= 0)
            {
                diasPlazo = 7;
            }

            Prestamo nuevoPrestamo = new Prestamo(0, libro, usuario, DateTime.Now, DateTime.Now.AddDays(diasPlazo));
            long idGenerado = prestamoService.AgregarPrestamo(nuevoPrestamo);

            libro.Disponible = false;
            libroService.ActualizarLibro(libro);

            Console.WriteLine($"\nPréstamo #{idGenerado} registrado en SQLite. El libro quedó marcado como no disponible.");
            Pausar();
        }

        static void RegistrarDevolucion()
        {
            Console.WriteLine("\n--- REGISTRAR DEVOLUCIÓN ---");
            Console.Write("Ingrese ID del préstamo a devolver: ");
            if (!long.TryParse(Console.ReadLine(), out long idPrestamo))
            {
                Console.WriteLine("ID inválido.");
                Pausar();
                return;
            }

            Prestamo? prestamo = prestamoService.BuscarPorId(idPrestamo);
            if (prestamo == null)
            {
                Console.WriteLine("Préstamo no encontrado.");
                Pausar();
                return;
            }

            if (prestamo.Estado == EstadoPrestamo.Devuelto)
            {
                Console.WriteLine("Este préstamo ya había sido devuelto previamente.");
                Pausar();
                return;
            }

            prestamo.FechaDevolucion = DateTime.Now;
            prestamo.Estado = EstadoPrestamo.Devuelto;
            prestamoService.ActualizarPrestamo(prestamo);

            if (prestamo.LibroPrestado != null)
            {
                prestamo.LibroPrestado.Disponible = true;
                libroService.ActualizarLibro(prestamo.LibroPrestado);
            }

            Console.WriteLine("\nDevolución procesada en SQLite. El libro vuelve a estar disponible.");
            Pausar();
        }

        static void FiltrarPrestamosPorEstado()
        {
            Console.WriteLine("\nSeleccione el estado: 1. Activo | 2. Devuelto | 3. Vencido");
            string? op = Console.ReadLine();
            EstadoPrestamo estado = op switch
            {
                "2" => EstadoPrestamo.Devuelto,
                "3" => EstadoPrestamo.Vencido,
                _ => EstadoPrestamo.Activo
            };

            var filtrados = prestamoService.BuscarPorEstado(estado);
            MostrarListaPrestamos(filtrados, $"PRÉSTAMOS EN ESTADO: {estado}");
        }

        static void MostrarListaPrestamos(List<Prestamo> lista, string tituloEncabezado)
        {
            Console.WriteLine($"\n--- {tituloEncabezado} ({lista.Count}) ---");
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay préstamos para mostrar.");
            }
            else
            {
                foreach (var p in lista)
                {
                    Console.WriteLine($"  * {p.ResumenCorto()} | Límite: {p.FechaLimite:yyyy-MM-dd} | Vencido: {(p.EstaVencido() ? "Sí" : "No")}");
                }
            }
            Pausar();
        }

        // =======================================================
        // OPCIÓN 4: REPORTES Y KPIS
        // =======================================================
        static void MostrarKpisGenerales()
        {
            Console.Clear();
            Console.WriteLine("=======================================================");
            Console.WriteLine("            REPORTES Y KPIS DEL SISTEMA                ");
            Console.WriteLine("=======================================================\n");

            Console.WriteLine("[INVENTARIO DE LIBROS]");
            Console.WriteLine($"  * Total de libros (SQL COUNT): {libroService.ObtenerTotalLibros()}");
            Console.WriteLine($"  * Libros disponibles:          {libroService.ObtenerLibrosDisponibles()}");
            Console.WriteLine($"  * Libros prestados:            {libroService.ObtenerLibrosPrestados()}\n");

            Console.WriteLine("[COMUNIDAD DE USUARIOS]");
            Console.WriteLine($"  * Total de usuarios (SQL):     {usuarioService.ObtenerTotalUsuarios()}");
            Console.WriteLine($"  * Usuarios activos:            {usuarioService.ObtenerUsuariosActivos()}");
            Console.WriteLine($"  * Usuarios inactivos:          {usuarioService.ObtenerUsuariosInactivos()}\n");

            Console.WriteLine("[MOVIMIENTO DE PRÉSTAMOS]");
            Console.WriteLine($"  * Total de préstamos (SQL):    {prestamoService.ObtenerTotalPrestamos()}");
            Console.WriteLine($"  * Préstamos activos (SQL):     {prestamoService.ObtenerPrestamosActivos()}");
            Console.WriteLine($"  * Préstamos vencidos:          {prestamoService.ObtenerPrestamosVencidos()}");
            Console.WriteLine($"  * Préstamos devueltos:         {prestamoService.ObtenerPrestamosDevueltos()}");
            Console.WriteLine($"  * Promedio de días:            {prestamoService.ObtenerPromedioDiasPrestamo():F1} días\n");

            Pausar();
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}