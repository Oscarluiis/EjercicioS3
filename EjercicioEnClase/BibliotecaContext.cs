namespace EjercicioEnClase;

/*
 * Esta clase simula una base de datos
 * En un proyecto real esto hereda de DbContext
 */

using System;
using System.Collections.Generic;
using System.Linq;

public class BibliotecaContext
{
    /*
     * Agregar una lista para simular la tabla Libros en la BDD
     * Inicializamos vacia para evitar errores de nulos
     */

    public List<Libro> Libros { get; set; } = new List<Libro>();
    
    /*
     * Contador para generar los ids automaticamente
     * Cada vez que agreguemos un libro, aumentará
     */
    private int _siguienteId = 1;
    
    /*
     * Metodo para agregar un libro nuevo
     */
    public void AgregarLibro(Libro libro)
    {
        // Le asignamos un id
        libro.Id = _siguienteId;
        
        // Aumentamos los ids
        _siguienteId++;
        
        // Libro nuevo = libro disponible
        libro.Disponibilidad = true;
        
        // Agregamos el libro a nuestra lista
        Libros.Add(libro);
        
        // Mostrar un mensaje de exito
        Console.WriteLine($"Libro agregado: {libro.Titulo} (ID: {libro.Id})");
    }
    
    // Metodo para buscar un libro por su ID
    public Libro BuscarLibroPorId(int id)
    {
        /*
         * FirstOrDefault agarra el primer libro con ese id
         * Si no lo encuentra entonces, null
         */
        return Libros.FirstOrDefault(l => l.Id == id);
    }
    //Metodo para prestar un libro
    public void PrestarLibro(int libroId, string nombreUsuario)
    {
        //Buscar un libro
        var libro = BuscarLibroPorId(libroId);
        
        // Validar que el libro existe
        if (libro == null)
        {
            Console.WriteLine($"Libro {libroId} no se encontro o no existe");
            return;
        }
        
        // Validar que este disponible
        if (!libro.Disponibilidad)
        {
            Console.WriteLine($"Libro {libroId} ya esta prestado");
            return;
        }
        
        // Marcarlo como no disponible
        libro.Disponibilidad = false;
        
        Console.WriteLine($"Prestamo registrado: {libro.Titulo} (ID: {libro.Id})");
    }
    // Metodo para devolver un libro
    public void DevolverLibro(int libroId)
    {
        //Buscar un libro
        var libro = BuscarLibroPorId(libroId);
        
        // Validar que el libro existe
        if (libro == null)
        {
            Console.WriteLine($"Libro {libroId} no se encontro o no existe");
            return;
        }
        
        // Validar si estaba prestado o no
        if (libro.Disponibilidad)
        {
            Console.WriteLine($"Libro {libroId} no estaba prestado");
            return;
        }
        
        libro.Disponibilidad = true;
        
        Console.WriteLine($"Devolucion registrada: {libro.Titulo} (ID: {libro.Id})");
    }
    
    /* Mostrar todos los libros
     ID - Titulo
     ISBN
     Año de publicacion
     Estado
     */
    
    public void ListarLibros()
    {
        foreach (var libro in Libros)
        {
            string estado = libro.Disponibilidad ? "Disponible" : "Prestado";
            Console.WriteLine($"ID: {libro.Id} - Titulo: {libro.Titulo} \nISBN: {libro.ISBN} \nAño: {libro.AnioPublicacion} \nEstado: {estado}");
        }
    }
    
}
