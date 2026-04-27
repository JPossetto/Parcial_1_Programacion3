using System.ComponentModel.DataAnnotations;

namespace Parcial_1___Joaquin_Possetto.Models
{
    public class Vehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La patente es obligatoria")]
        public string Patente { get; set; }

        [Required(ErrorMessage = "El tipo de vehiculo es obligatorio")]
        public string TipoVehiculo { get; set; }

        [Required]
        [Range(1950, int.MaxValue, ErrorMessage = "El año debe ser mayor o igual a 1950")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "El nombre del dueño es obligatorio")]
        public string NombreDuenio { get; set; }
    }
}