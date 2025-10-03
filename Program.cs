using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaApp
{
    class Libro
    {
        public string ISBN { get; private set; }
        public string Titulo { get; private set; }
        public string Autor { get; private set; }
        public int TotalCopias { get; set; }
        public int CopiasDisponibles { get; set; }

        public Libro(string isbn, string titulo, string autor, int copias = 1)
        {
            ISBN = isbn;
            Titulo = titulo;
            Autor = autor;
            TotalCopias = copias;
            CopiasDisponibles = copias;
        }

        public override string ToString()
        {
            return $"ISBN:{ISBN} | {Titulo} - {Autor} | Disponibles: {CopiasDisponibles}/{TotalCopias}";
        }
    }

    class Usuario
    {
        public string Id { get; private set; }
        public string Nombre { get; private set; }

        public Usuario(string id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }

        public override string ToString()
        {
            return $"{Id} - {Nombre}";
        }
    }

    class Prestamo
    {
        public int IdPrestamo { get; private set; }
        public string ISBN { get; private set; }
        public string IdUsuario { get; private set; }
        public DateTime FechaPrestamo { get; private set; }
        public DateTime? FechaDevolucion { get; private set; }

        public Prestamo(int idPrestamo, string isbn, string idUsuario)
        {
            IdPrestamo = idPrestamo;
            ISBN = isbn;
            IdUsuario = idUsuario;
            FechaPrestamo = DateTime.Now;
            FechaDevolucion = null;
        }

        public bool EstaActivo()
        {
            return FechaDevolucion == null;
        }

        public void MarcarDevuelto()
        {
            FechaDevolucion = DateTime.Now;
        }

        public override string ToString()
        {
            string estado = EstaActivo() ? "Activo" : $"Devuelto: {FechaDevolucion.Value.ToString("yyyy-MM-dd HH:mm")}";
            return $"Préstamo {IdPrestamo} | ISBN:{ISBN} | Usuario:{IdUsuario} | {FechaPrestamo.ToString("yyyy-MM-dd HH:mm")} | {estado}";
        }
    }

    class Biblioteca
    {
        private Dictionary<string, Libro> libros = new Dictionary<string, Libro>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, Usuario> usuarios = new Dictionary<string, Usuario>(StringComparer.OrdinalIgnoreCase);
        private List<Prestamo> prestamos = new List<Prestamo>();
        private int siguienteIdPrestamo = 1;


        public void AgregarLibro(string isbn, string titulo, string autor, int copias = 1)
        {
            if (libros.ContainsKey(isbn))
            {
                var libro = libros[isbn];
                libro.TotalCopias += copias;
                libro.CopiasDisponibles += copias;
                Console.WriteLine($"Se agregaron {copias} copias al ISBN {isbn}.");
            }
            else
            {
                libros[isbn] = new Libro(isbn, titulo, autor, copias);
                Console.WriteLine($"Libro agregado: {titulo} (ISBN {isbn}).");
            }
        }

        public void ListarLibros()
        {
            if (!libros.Any())
            {
                Console.WriteLine("No hay libros en la biblioteca.");
                return;
            }
            foreach (var libro in libros.Values)
                Console.WriteLine(libro);
        }

        public List<Libro> BuscarLibros(string consulta)
        {
            var q = consulta.Trim().ToLower();
            var resultados = libros.Values.Where(l =>
                l.Titulo.ToLower().Contains(q) ||
                l.Autor.ToLower().Contains(q) ||
                l.ISBN.Equals(consulta, StringComparison.OrdinalIgnoreCase)
            ).ToList();
            return resultados;
        }


        public void AgregarUsuario(string id, string nombre)
        {
            if (usuarios.ContainsKey(id))
            {
                Console.WriteLine("El usuario ya existe.");
                return;
            }
            usuarios[id] = new Usuario(id, nombre);
            Console.WriteLine($"Usuario agregado: {nombre} ({id}).");
        }

        public Prestamo PrestarLibro(string isbn, string idUsuario)
        {
            if (!libros.ContainsKey(isbn))
            {
                Console.WriteLine("No existe ese ISBN en la biblioteca.");
                return null;
            }
            if (!usuarios.ContainsKey(idUsuario))
            {
                Console.WriteLine("Usuario no registrado.");
                return null;
            }
            var libro = libros[isbn];
            if (libro.CopiasDisponibles <= 0)
            {
                Console.WriteLine("No hay copias disponibles para préstamo.");
                return null;
            }

            var prestamo = new Prestamo(siguienteIdPrestamo++, isbn, idUsuario);
            prestamos.Add(prestamo);
            libro.CopiasDisponibles -= 1;
            Console.WriteLine($"Préstamo realizado: {prestamo}");
            return prestamo;
        }

        public void DevolverLibro(int idPrestamo)
        {
            var prestamo = prestamos.FirstOrDefault(p => p.IdPrestamo == idPrestamo);
            if (prestamo == null)
            {
                Console.WriteLine("No se encontró préstamo con ese ID.");
                return;
            }
            if (!prestamo.EstaActivo())
            {
                Console.WriteLine("Ese préstamo ya fue devuelto.");
                return;
            }
            prestamo.MarcarDevuelto();
            if (libros.ContainsKey(prestamo.ISBN))
                libros[prestamo.ISBN].CopiasDisponibles += 1;
            Console.WriteLine($"Préstamo {idPrestamo} devuelto correctamente.");
        }

        public void ListarPrestamosActivos()
        {
            var activos = prestamos.Where(p => p.EstaActivo()).ToList();
            if (!activos.Any())
            {
                Console.WriteLine("No hay préstamos activos.");
                return;
            }
            foreach (var p in activos) Console.WriteLine(p);
        }

        public void HistorialPorUsuario(string idUsuario)
        {
            if (!usuarios.ContainsKey(idUsuario))
            {
                Console.WriteLine("Usuario no registrado.");
                return;
            }
            var historial = prestamos.Where(p => p.IdUsuario.Equals(idUsuario, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!historial.Any())
            {
                Console.WriteLine("No hay historial de préstamos para este usuario.");
                return;
            }
            foreach (var p in historial) Console.WriteLine(p);
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            var biblioteca = new Biblioteca();

            
            biblioteca.AgregarUsuario("1001", "Ana");
            biblioteca.AgregarUsuario("1002", "Juan");
            biblioteca.AgregarLibro("978-014", "La Odisea", "Homero", 2);
            biblioteca.AgregarLibro("978-013", "El lenguaje C", "Kernighan & Ritchie", 1);
            biblioteca.AgregarLibro("978-014", "La Iliada", "Homero", 1);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== SISTEMA BIBLIOTECA ===");
                Console.WriteLine("1) Agregar libro");
                Console.WriteLine("2) Listar libros");
                Console.WriteLine("3) Buscar libros");
                Console.WriteLine("4) Agregar usuario");
                Console.WriteLine("5) Prestar libro");
                Console.WriteLine("6) Devolver libro");
                Console.WriteLine("7) Listar préstamos activos");
                Console.WriteLine("8) Historial de usuario");
                Console.WriteLine("0) Salir");
                Console.Write("Elige una opción: ");
                var opcion = Console.ReadLine();

                Console.WriteLine();
                switch (opcion)
                {
                    case "1":
                        Console.Write("ISBN: ");
                        var isbn = Console.ReadLine();
                        Console.Write("Título: ");
                        var titulo = Console.ReadLine();
                        Console.Write("Autor: ");
                        var autor = Console.ReadLine();
                        Console.Write("Cantidad de copias: ");
                        if (!int.TryParse(Console.ReadLine(), out int copias)) copias = 1;
                        biblioteca.AgregarLibro(isbn, titulo, autor, copias);
                        break;
                    case "2":
                        biblioteca.ListarLibros();
                        break;
                    case "3":
                        Console.Write("Ingrese título, autor o ISBN: ");
                        var consulta = Console.ReadLine();
                        var encontrados = biblioteca.BuscarLibros(consulta);
                        if (!encontrados.Any()) Console.WriteLine("No se encontraron resultados.");
                        else foreach (var l in encontrados) Console.WriteLine(l);
                        break;
                    case "4":
                        Console.Write("ID usuario: ");
                        var idUsuario = Console.ReadLine();
                        Console.Write("Nombre: ");
                        var nombre = Console.ReadLine();
                        biblioteca.AgregarUsuario(idUsuario, nombre);
                        break;
                    case "5":
                        Console.Write("ISBN a prestar: ");
                        var isbnPrestamo = Console.ReadLine();
                        Console.Write("ID usuario: ");
                        var idUsuarioPrestamo = Console.ReadLine();
                        biblioteca.PrestarLibro(isbnPrestamo, idUsuarioPrestamo);
                        break;
                    case "6":
                        Console.Write("ID de préstamo a devolver: ");
                        if (int.TryParse(Console.ReadLine(), out int idPrestamo))
                            biblioteca.DevolverLibro(idPrestamo);
                        else
                            Console.WriteLine("ID inválido.");
                        break;
                    case "7":
                        biblioteca.ListarPrestamosActivos();
                        break;
                    case "8":
                        Console.Write("ID usuario para historial: ");
                        var idHistorial = Console.ReadLine();
                        biblioteca.HistorialPorUsuario(idHistorial);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
    }
}
