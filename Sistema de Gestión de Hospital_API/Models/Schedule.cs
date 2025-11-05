using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Gestión_de_Hospital_API.Models
{
    public class Schedule
    {

        [Key]
        public int Id { get; set; }      // Identificador único del tipo de usuario
        public string  Time { get; set; } = string.Empty;  // Nombre del tipo de usuario (por ejemplo: Administrador, Doctor, Paciente)
    }
}
