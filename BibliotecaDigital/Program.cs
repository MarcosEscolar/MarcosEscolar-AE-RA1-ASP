using System;

public class Program
{
    private static List<ContenidoVisual> _listaPeliculas = new List<Peliculas>
        {
            new Peliculas { Titulo = "Interstellar", DuracionMIN = 169, ResolucionPublico = "440p", Director = "Christopher Nolan" },
            new Peliculas { Titulo = "Feast", DuracionMIN = 7, ResolucionPublico = "4K", Director = "Christopher Nolan" }
        };

    private static List<ContenidoAuditivo> _listaCanciones = new List<Canciones>
        {
            new Canciones { Titulo = "Bohemian Rhapsody", DuracionMIN = 6, bitrate= 320, Licencias=true },
            new Canciones { Titulo = "The House Of The Rising Sun", DuracionMIN = 5, bitrate= 128, Licencias=false }
        };
    

    static void Main()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("Menú de Biblioteca Digital:");
            Console.WriteLine("1. Ver Catalogo");
            Console.WriteLine("2. Reproducir contenido del catalogo");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Describir();
                    break;
                case "2":
                    Submenu();
                    break;
                case "3":
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }

        Submenu()
    }

    
    
    }
    



