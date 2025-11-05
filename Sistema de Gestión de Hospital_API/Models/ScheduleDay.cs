using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_de_Gestión_de_Hospital_API.Models
{
    public class ScheduleDay
    {

        [Key]
        public int Id { get; set; }      // Identificador único del tipo de usuario
        public DateOnly schuduleday { get; set; }
        public int ScheduleId { get; set; }        // Foreign key to user state (Active/Inactive)
        [ForeignKey("ScheduleId ")]
        public Schedule schedule { get; set; }  
    }
}
