using System.ComponentModel.DataAnnotations;

namespace InmobiliariaApi.Models
{
    public class Pago
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int NumeroPago { get; set; }

    [Required]
    [Range(0.01, 1000000)]
    public DateTime FechaPago { get; set; }

    [Required]
    public decimal Monto { get; set; }

    [Required]
    public int ContratoId { get; set; }

    public required Contrato Contrato { get; set; }

    public DateTime? FechaUpdate { get; set; }
}
}