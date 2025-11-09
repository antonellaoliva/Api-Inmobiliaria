using System.ComponentModel.DataAnnotations;

namespace InmobiliariaApi.Models
{
    public class Garante
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public required string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        public required string Apellido { get; set; }

        [Required]
        [StringLength(20)]
        public required string Dni { get; set; }

        [Required]
        [StringLength(20)]
        public required string Telefono { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public required string Email { get; set; }
    }
}