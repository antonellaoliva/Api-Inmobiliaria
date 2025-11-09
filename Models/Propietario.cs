using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InmobiliariaApi.Models
{
    public class Propietario
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public required string Nombre { get; set; }

        [Required, StringLength(50)]
        public required string Apellido { get; set; }

        [Required, StringLength(20)]
        public required string Dni { get; set; }

        [Required, StringLength(20)]
        public required string Telefono { get; set; }

        [Required, EmailAddress]
        public required string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public required string Clave { get; set; }

        public string? Avatar { get; set; }

        [NotMapped]
        public IFormFile? AvatarFile { get; set; }
        [NotMapped]
        public string? ClaveNueva { get; set; }
    }
}