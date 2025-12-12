namespace Examen2
{
    internal class Program
    


        {
            static List<Pelicula> peliculas = new List<Pelicula>();

            static void Main()
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== Sistema de Peliculas ===");
                    Console.WriteLine("1. Ingresar");
                    Console.WriteLine("2. Ver lista");
                    Console.WriteLine("3. Modificar");
                    Console.WriteLine("4. Eliminar");
                    Console.WriteLine("0. Salir");
                    Console.Write("Seleccione una opcion: ");

                    int opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            IngresarPelicula();
                            break;

                        case 2:
                            VerLista();
                            break;

                        case 3:
                            Modificar();
                            break;

                        case 4:
                            Eliminar();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Opcion no valida");
                            Console.ReadKey();
                            break;
                    }
                }
            }

            // ------------------------------
            // FUNCION INGRESAR
            // ------------------------------
            static void IngresarPelicula()
            {
                Console.Clear();
                Console.WriteLine("=== Ingresar Pelicula ===");

                Pelicula p = new Pelicula();

                Console.Write("Id: ");
                p.Id = int.Parse(Console.ReadLine());

                Console.Write("Nombre: ");
                p.Nombre = Console.ReadLine();

                Console.WriteLine("Categoria:");
                Console.WriteLine("1. Accion");
                Console.WriteLine("2. Anime");
                Console.WriteLine("3. Comedia");
                Console.Write("Seleccione categoria: ");
                int cat = int.Parse(Console.ReadLine());

                if (cat == 1) p.Categoria = "Accion";
                if (cat == 2) p.Categoria = "Anime";
                if (cat == 3) p.Categoria = "Comedia";

                peliculas.Add(p);

                Console.WriteLine("Pelicula guardada!");
                Console.ReadKey();
            }

            // ------------------------------
            // FUNCION LISTA
            // ------------------------------
            static void VerLista()
            {
                Console.Clear();
                Console.WriteLine("=== Lista de Peliculas ===");

                foreach (var p in peliculas)
                {
                    Console.WriteLine($"{p.Id} - {p.Nombre} - {p.Categoria}");
                }

                Console.WriteLine("\n0. Atras");
                Console.ReadKey();
            }

            // ------------------------------
            // FUNCION MODIFICAR
            // ------------------------------
            static void Modificar()
            {
                Console.Clear();
                Console.WriteLine("=== Modificar Pelicula ===");
                Console.Write("Ingrese Id de la pelicula: ");
                int id = int.Parse(Console.ReadLine());

                Pelicula p = peliculas.Find(x => x.Id == id);

                if (p == null)
                {
                    Console.WriteLine("No existe esa pelicula.");
                    Console.ReadKey();
                    return;
                }

                Console.Write("Nuevo nombre: ");
                p.Nombre = Console.ReadLine();

                Console.WriteLine("Nueva categoria:");
                Console.WriteLine("1. Accion");
                Console.WriteLine("2. Anime");
                Console.WriteLine("3. Comedia");
                Console.Write("Seleccione categoria: ");
                int cat = int.Parse(Console.ReadLine());

                if (cat == 1) p.Categoria = "Accion";
                if (cat == 2) p.Categoria = "Anime";
                if (cat == 3) p.Categoria = "Comedia";

                Console.WriteLine("Modificado!");
                Console.ReadKey();
            }

            // ------------------------------
            // FUNCION ELIMINAR
            // ------------------------------
            static void Eliminar()
            {
                Console.Clear();
                Console.WriteLine("=== Eliminar Pelicula ===");
                Console.Write("Ingrese Id: ");
                int id = int.Parse(Console.ReadLine());

                Pelicula p = peliculas.Find(x => x.Id == id);

                if (p == null)
                {
                    Console.WriteLine("No existe.");
                    Console.ReadKey();
                    return;
                }

                peliculas.Remove(p);
                Console.WriteLine("Eliminada!");
                Console.ReadKey();
            }
        }

        class Pelicula
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Categoria { get; set; }
        }
    }
