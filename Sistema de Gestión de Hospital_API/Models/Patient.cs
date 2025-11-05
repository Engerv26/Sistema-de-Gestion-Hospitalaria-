using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_de_Gestión_de_Hospital_API.Models
{
    public class Patient
    {

        [Key]
        public int Id { get; set; }                        // Identificador único del paciente
        public string FirstName { get; set; } = string.Empty;   // Nombre del paciente
        public string LastName { get; set; } = string.Empty;    // Apellido del paciente
        public string Identification { get; set; } = string.Empty; // Cédula o número de identificación
        public DateTime DateOfBirth { get; set; }           // Fecha de nacimiento
        public string Gender { get; set; } = string.Empty;  // Género del paciente
        public string Address { get; set; } = string.Empty; // Dirección del paciente
        public string PhoneNumber { get; set; } = string.Empty; // Teléfono de contacto
        public string Email { get; set; } = string.Empty;   // Correo electrónico
        public int StateId { get; set; }                        // Foreign key to user state (Active/Inactive)
        [ForeignKey("StateId")]
        public State State { get; set; }

        public List<User> Doctors { get; set; }
        public List<Appointment>appointments { get; set; }
    
    }
}
