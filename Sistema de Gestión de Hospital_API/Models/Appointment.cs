using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_de_Gestión_de_Hospital_API.Models
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }                           // Identificador único de la cita
        public int PatientId { get; set; }                    // Relación con el paciente
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }
        public int DoctorId { get; set; }                     // Relación con el doctor
        [ForeignKey("DoctorId")]
        public User Doctor { get; set; }
        public DateOnly AppointmentDate { get; set; }         // Fecha y hora de la cita
        public string Reason { get; set; } = string.Empty;    // Motivo de la cita (consulta, chequeo, etc.)
        public string Notes { get; set; } = string.Empty;     // Notas adicionales o diagnóstico
        public int StateId { get; set; }                      // Estado de la cita (Programada, Completada, Cancelada)
        [ForeignKey("StateId")]
        public State State { get; set; }

        public int DepartmenId { get; set; }
        [ForeignKey("DepartmenId")]
        public Department Department { get; set; }

        public List<Schedule> schedules { get; set; }
        
    }
}
