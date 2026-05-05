namespace EjercicioEnClase;
/*
 * Entidad: Libro
 * Esta clase representa un libro en nuestra biblioteca
 * Es una POCO - una clase simple sin dependencias
 */

using System.ComponentModel.DataAnnotations;

public class Libro
{
    /*
     * La clave primary - id
     * Sirve para que lo incrementemos automaticamente
     */
    public int Id { get; set; }
    
    /*
     * El titulo del libro
     * [Required] que el campo es obligatorio
     * [MaxLength] limitar la cantidad de caracteres
     */
    [Required]
    [MaxLength(200)]
    public string Titulo { get; set; }
    
    /*
     * ISBN - es un codigo unico para cada libro
     */
    [Required]
    public string ISBN { get; set; }
    
    /*
     * Año de publicación
     */
    public int AnioPublicacion { get; set; }
    
    /*
     * Flag para saber si el libro esta disponible o no
     */
    public bool Disponibilidad { get; set; }
    
}