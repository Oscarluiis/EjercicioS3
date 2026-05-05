namespace EjercicioEnClase;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Biblioteca simple");
        
        // Creamos nuestro primer contexto
        var biblioteca = new BibliotecaContext();
        
        // Agregar libros
        Console.WriteLine("Agregando libros");

        var libro1 = new Libro
        {
            Titulo = "Cien años de soledad",
            ISBN = "9999991",
            AnioPublicacion = 1967
        };
        biblioteca.AgregarLibro(libro1);
        
        var libro2 = new Libro
        {
            Titulo = "Cuentos y leyendas",
            ISBN = "9999992",
            AnioPublicacion = 2001
        };
        biblioteca.AgregarLibro(libro2);
        
        var libro3 = new Libro
        {
            Titulo = "Blanca Olmedo",
            ISBN = "9999993",
            AnioPublicacion = 2007
        };
        biblioteca.AgregarLibro(libro3);
        
        biblioteca.ListarLibros();
        
        //Realizar prestamos
        Console.WriteLine("\nRealizando prestamos");
        biblioteca.PrestarLibro(1,"Juan Perez");
        biblioteca.PrestarLibro(3,"Maria Garcia");
        
        // Intentar un libro ya prestado
        Console.WriteLine("\nProbando validaciones");
        biblioteca.PrestarLibro(1, "Carlos Lopez");
        
        Console.WriteLine("\nActualizado");
        biblioteca.ListarLibros();
        
        Console.WriteLine("\nDevolviendo libros");
        biblioteca.DevolverLibro(1);
        
        Console.WriteLine("\nActualizado");
        biblioteca.ListarLibros();
    }
}