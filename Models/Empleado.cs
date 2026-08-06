using System.ComponentModel.DataAnnotations;

namespace EmpleadosApp.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede superar 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "El apellido no puede superar 50 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cédula es obligatoria")]
        [StringLength(15, ErrorMessage = "La cédula no puede superar 15 caracteres")]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; } = string.Empty;

        [Required(ErrorMessage = "El cargo es obligatorio")]
        [StringLength(50)]

        public string Cargo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El salario es obligatorio")]
        [Range(0, 1000000, ErrorMessage = "El salario debe estar entre 0 y 1,000,000")]
        public decimal Salario { get; set; }

        [Required(ErrorMessage = "La fecha de contratación es obligatoria")]
        [Display(Name = "Fecha de contratación")]
        [DataType(DataType.Date)]
        public DateTime FechaContratacion { get; set; }

        public bool Activo { get; set; } = true;
    }
}