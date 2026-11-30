# 📚 Sistema de Gestión de Biblioteca - SQLite y Patrón Repositorio (EV10)

Aplicación de consola desarrollada en **C# (.NET 8.0)** que sustituye el almacenamiento en memoria por persistencia relacional en **SQLite** mediante **ADO.NET (`Microsoft.Data.Sqlite`)**, implementando el **Patrón Repositorio** basado en interfaces, transacciones y manejo controlado de excepciones, según la guía **GFPI-F-135 V04** del SENA (ADSO).

> **Nota técnica sobre la versión del SDK (.NET 8.0):**  
> Aunque el enunciado de referencia menciona .NET 10, este proyecto fue iniciado y estructurado desde las fases previas del Sistema de Biblioteca sobre **.NET 8.0 (LTS)** utilizando el paquete oficial **`Microsoft.Data.Sqlite` (`8.0.*`)**. Se conserva .NET 8.0 de manera intencional para mantener plena compatibilidad con la solución base y sus dependencias existentes, garantizando el soporte completo de ADO.NET, transacciones, consultas parametrizadas y tablas SQLite `STRICT` sin alterar la estabilidad del proyecto.

---

## 🏗️ Arquitectura por capas

- **`BibliotecaMenu/Data/Database.cs`**: Construye la cadena de conexión con `SqliteConnectionStringBuilder` (`Mode = ReadWriteCreate`, `ForeignKeys = true`), ubica `biblioteca.db` en `Environment.SpecialFolder.LocalApplicationData` (`BibliotecaMenu/biblioteca.db`) e inicializa el esquema mediante `Initialize()`.
- **`BibliotecaMenu/models/`**: Entidades de dominio (`Libro`, `Usuario`, `Prestamo`, `EstadoPrestamo`).
- **`BibliotecaMenu/Repositories/`**: Interfaces (`ILibroRepository`, `IUsuarioRepository`, `IPrestamoRepository`) e implementaciones SQLite con consultas parametrizadas (`Parameters.AddWithValue`), `RETURNING id`, liberación de recursos con `using` y métodos privados de mapeo.
- **`BibliotecaMenu/services/`**: Lógica y validaciones de negocio (`LibroService`, `UsuarioService`, `PrestamoService`), búsquedas, ordenaciones, KPIs resueltos con `ExecuteScalar()` y excepciones personalizadas (`BibliotecaExceptions.cs`).
- **`BibliotecaMenu/Program.cs`**: Inyección de dependencias, captura global de excepciones y navegación interactiva en consola.

---

## 🗄️ Esquema de Base de Datos (`STRICT`)

Al iniciar la aplicación se crean automáticamente las siguientes tablas en SQLite:

- **`libros`**: `id` (PK), `isbn` (`UNIQUE`, `CHECK`), `titulo` (`CHECK`), `autor` (`CHECK`), `categoria` (`CHECK`), `disponible` (`INTEGER` 0/1).
- **`usuarios`**: `id` (PK), `documento` (`UNIQUE`, `CHECK`), `nombre` (`CHECK`), `correo` (`CHECK`), `activo` (`INTEGER` 0/1).
- **`prestamos`**: `id` (PK), `libro_id` (FK → `libros.id` `ON DELETE RESTRICT`), `usuario_id` (FK → `usuarios.id` `ON DELETE RESTRICT`), `fecha_prestamo` (`TEXT` ISO 8601), `fecha_limite` (`TEXT` ISO 8601), `fecha_devolucion` (`TEXT` NULL), `estado` (`TEXT` `CHECK` en `'Activo'`, `'Devuelto'`, `'Vencido'`).

---

## 🚀 Requisitos y ejecución

1. Tener instalado **.NET SDK 8.0** (LTS).
2. Clonar el repositorio y restaurar dependencias:
   ```bash
   git clone [https://github.com/enderjimenez/biblioteca-menu.git](https://github.com/enderjimenez/biblioteca-menu.git)
   cd biblioteca-menu
   dotnet restore BibliotecaMenu/BibliotecaMenu.csproj
   ```
3. Ejecutar la aplicación:
   ```bash
   dotnet run --project BibliotecaMenu/BibliotecaMenu.csproj
   ```

---

## 🌿 Flujo de trabajo Git Flow

```text
main (tag: v1.1.0)
 └── release/1.1.0
      └── develop
           ├── feature/sqlite-setup
           ├── feature/database-schema
           ├── feature/libro-repository
           ├── feature/usuario-repository
           ├── feature/prestamo-repository
           ├── feature/services-refactor
           ├── feature/prestamo-transactions
           └── feature/docs-readme-ev10
```

- **`main` (`v1.1.0`)**: Rama de producción con las entregas estables consolidadas y etiquetadas.
- **`release/1.1.0`**: Rama de estabilización creada desde `develop` para preparar el cierre de la versión e integrarla en `main` y `develop`.
- **`develop`**: Rama principal de integración donde convergen todos los módulos funcionales mediante merges con historial (`--no-ff`).
- **`feature/*`**: Ramas independientes por cada incremento técnico (configuración SQLite, esquema `STRICT`, repositorios, refactorización de servicios, transacciones y documentación).
