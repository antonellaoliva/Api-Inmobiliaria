using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InmobiliariaApi.Models
{
    public class Contrato
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IdInquilino { get; set; }

    [Required]
    public int IdInmueble { get; set; }

    [Required]
    public DateTime FechaDesde { get; set; }

    [Required]
    public DateTime FechaHasta { get; set; }

    [Required]
    public int IdGarante { get; set; }

    public DateTime? FechaCancelado { get; set; }

    [ForeignKey(nameof(IdInquilino))]
    public  Inquilino? Inquilino { get; set; }

    [ForeignKey(nameof(IdInmueble))]
    public  Inmueble? Inmueble { get; set; }

    [ForeignKey(nameof(IdGarante))]
    public  Garante? Garante { get; set; }

    public decimal Precio { get; set; }

    public byte Estado { get; set; }
}
}