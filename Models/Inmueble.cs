using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InmobiliariaApi.Models
{
    public class Inmueble
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public required string Direccion { get; set; }

    [Required]
    public int Ambiente { get; set; }

    [Required]
    public int Superficie { get; set; }

    [Required]
    public decimal Latitud { get; set; }

    [Required]
    public decimal Longitud { get; set; }

    [Required]
    [ForeignKey("Duenio")]
    public int IdPropietario { get; set; }

    public Propietario? Duenio { get; set; }

    public decimal Precio { get; set; }

    public byte Estado { get; set; }

    public required string Imagen { get; set; }

    [NotMapped]
    public IFormFile? ImagenInmo { get; set; }
}
}