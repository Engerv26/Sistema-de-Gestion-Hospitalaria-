using System.Linq.Expressions;

namespace Sistema_de_Gestión_de_Hospital_API.Models.DTOS
{
    public class AppointmentDtos
    {

        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int StateId { get; set; }
        public int DepartmenId { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<int> SchedulesIds { get; set; } = new();
    }
}
