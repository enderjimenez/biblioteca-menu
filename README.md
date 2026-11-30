# 📚 Sistema de Gestión de Biblioteca (Console App C# - EV10)

Aplicación de consola desarrollada en **C# (.NET 8)** bajo el paradigma de **Programación Orientada a Objetos (POO)**, implementando **persistencia relacional en SQLite** y el **Patrón Repositorio**, siguiendo los lineamientos de la guía **GFPI-F-135 V04** del SENA (Tecnología en Análisis y Desarrollo de Software - ADSO).

---

## 📌 Tabla de Contenidos

1. [Descripción General](#-descripción-general)
2. [Arquitectura y Patrón Repositorio](#-arquitectura-y-patrón-repositorio)
3. [Esquema de Base de Datos (SQLite)](#-esquema-de-base-de-datos-sqlite)
4. [Reglas de Negocio y Módulos](#-reglas-de-negocio-y-módulos)
5. [Requisitos y Ejecución](#-requisitos-y-ejecución)
6. [Estructura del Proyecto y Git Flow](#-estructura-del-proyecto-y-git-flow)

---

## 📖 Descripción General

Sistema administrativo de consola para la gestión integral de una biblioteca. A diferencia de las fases iniciales de simulación, esta versión implementa **almacenamiento persistente real en disco mediante SQLite**, desacoplando la lógica de acceso a datos de la interfaz de usuario y validando todas las entradas por consola mediante `int.TryParse`.

---

## 🏗️ Arquitectura y Patrón Repositorio

El proyecto separa responsabilidades en capas para facilitar el mantenimiento y la escalabilidad:

- **Models (Entidades de Dominio):** Clases `Libro`, `Usuario` y `Prestamo` con sus propiedades y estados.
- **Data (Contexto de Base de Datos):** Encargado de gestionar la conexión a SQLite e inicializar automáticamente las tablas al arrancar la aplicación (`CREATE TABLE IF NOT EXISTS`).
- **Repositories (Patrón Repositorio):** Contratos mediante interfaces (`ILibroRepository`, `IUsuarioRepository`, `IPrestamoRepository`) y sus implementaciones concretas en SQLite con consultas SQL parametrizadas para evitar inyección SQL.
- **Services / UI:** Validación de reglas de negocio antes de ejecutar operaciones en base de datos y navegación interactiva por menús y submenús.

---

## 🗄️ Esquema de Base de Datos (SQLite)

Al ejecutar el sistema, se genera automáticamente la base de datos local con las siguientes tablas y relaciones:

1. **`Libros`**: `Id` (PK), `ISBN` (UNIQUE), `Titulo`, `Autor`, `Anio`, `Categoria`, `Disponible` (INTEGER/BOOLEAN).
2. **`Usuarios`**: `Id` (PK), `Documento` (UNIQUE), `Nombre`, `Contacto`, `Activo` (INTEGER/BOOLEAN).
3. **`Prestamos`**: `Id` (PK), `LibroId` (FK → `Libros.Id`), `UsuarioId` (FK → `Usuarios.Id`), `FechaPrestamo`, `FechaLimite`, `FechaDevolucion`, `Estado` (`Activo` / `Cerrado`).

---

## ✨ Reglas de Negocio y Módulos

- **Módulo de Libros:** Registro con validación de ISBN único, consulta por ID/ISBN, listados filtrados desde BD (todos, disponibles, prestados), actualización por campo y **eliminación bloqueada si el libro está prestado**.
- **Módulo de Usuarios:** Registro con documento único, listado, consulta de detalle, edición de datos, activación/desactivación y **eliminación bloqueada si tiene préstamos activos**.
- **Módulo de Préstamos y Devoluciones:** Creación de préstamos verificando disponibilidad del libro y estado activo del usuario; actualización automática de disponibilidad en SQLite al prestar (`Disponible = 0`) y al devolver (`Disponible = 1`).
- **Búsqueda y Reportes:** Consultas reales sobre SQLite por criterios de libro/usuario y generación de reportes (por usuario, por libro, préstamos vencidos y resumen general).
- **Gestión de Datos y Salida:** Operaciones de respaldo/reinicio de datos y cierre controlado del programa con validación estricta `(S/N)`.

---

## 🚀 Requisitos y Ejecución

1. Tener instalado **.NET SDK 8.0** o superior.
2. Clonar el repositorio e ingresar al directorio del proyecto:
   ```bash
   git clone [https://github.com/enderjimenez/biblioteca-menu.git](https://github.com/enderjimenez/biblioteca-menu.git)
   cd biblioteca-menu
   ```
3. Restaurar dependencias NuGet (`Microsoft.Data.Sqlite`) y ejecutar la aplicación:
   ```bash
   dotnet restore
   dotnet run
   ```

---

## 📂 Estructura del Proyecto y Git Flow

```text
biblioteca-menu/
├── Data/              # Conexión e inicialización automática de SQLite
├── Models/            # Entidades de dominio (Libro, Usuario, Prestamo)
├── Repositories/      # Interfaces e implementaciones SQLite (CRUD)
├── Services/          # Lógica y validaciones de negocio
├── UI/                # Menús y submenús de consola
├── Program.cs         # Punto de entrada de la aplicación
├── .gitignore         # Excluye bin/, obj/ y bases de datos locales (*.db)
└── README.md          # Documentación técnica del proyecto
```

### Control de Versiones (Git Flow)
El desarrollo se gestionó mediante las ramas base `main` y `develop`, integrando cada funcionalidad desde ramas `feature/*` hacia `develop` y consolidando la entrega final en `main`.