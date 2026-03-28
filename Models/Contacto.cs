
using System.ComponentModel.DataAnnotations;
namespace ProyectoEjemploMVC.Models
{
    public class Contacto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre debe tener entre 1 y 100 caracteres")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "El formato de correo no es válido")]
        [StringLength(100, ErrorMessage = "El correo debe tener entre 1 y 100 caracteres")]
        public string Correo { get; set; }
        [Required(ErrorMessage = "El teléfono es requerido")]
        [MaxLength(20, ErrorMessage = "El teléfono debe tener como máximo 20 caracteres")]
        [MinLength(10, ErrorMessage = "El teléfono debe tener como mínimo 10 caracteres")]
        [Phone(ErrorMessage = "El teléfono no es válido")]
        public string Telefono { get; set; }
        [StringLength(250, ErrorMessage = "La dirección debe tener como máximo 250 caracteres")]
        public string Direccion { get; set; }
    }
}