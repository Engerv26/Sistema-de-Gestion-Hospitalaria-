using Microsoft.EntityFrameworkCore;
using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;
using Sistema_de_Gestión_de_Hospital_API.Sistema_de_Gestión_de_Hospital_API;

namespace Sistema_de_Gestión_de_Hospital_API.Services
{
    public class AppointmentService : IAppointmentService
    {

        private readonly ApplicationdbContext _context;

        public AppointmentService(ApplicationdbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Schedule>> GeSchedueltAllAsync() {

			return await _context.Schedules
			  
			   .ToListAsync();

		}
		public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.State)
                .Include(a => a.Department)
                .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.State)
                .Include(a => a.Department)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Appointment> CreateAsync(AppointmentDtos dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Los datos de la cita son obligatorios.");

            // 🔹 IMPORTANTE:
            // Tu DTO actual trae nombres (PatientName, DoctorName, StateName, DepartmentName)
            // pero NO trae los IDs de paciente, doctor, estado ni departamento.
            // Así que aquí voy a asumir que TÚ los tienes en el controller y los pasas como parámetros
            // o que vas a ampliar el DTO. Para dejarlo funcional, agrego los 4 IDs aquí:

            // 👉 Si quieres, métele estos campos al DTO:
            // public int PatientId { get; set; }
            // public int DoctorId { get; set; }
            // public int StateId { get; set; }
            // public int DepartmenId { get; set; }

            // Por ahora lo haré suponiendo que los trae el DTO:
            // (si no los trae, dímelo y te lo separo en DTO de entrada / DTO de salida)
            int patientId = dto.PatientId;      // <-- agrega estas props al DTO
            int doctorId = dto.DoctorId;
            int stateId = dto.StateId;
            int departmentId = dto.DepartmenId;

            // 1. Validar llaves foráneas
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
                throw new Exception("El paciente no existe.");

            var doctorExists = await _context.Users.AnyAsync(u => u.Id == doctorId);
            if (!doctorExists)
                throw new Exception("El doctor no existe.");

            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == departmentId);
            if (!departmentExists)
                throw new Exception("El departamento no existe.");

            var stateExists = await _context.States.AnyAsync(s => s.Id == stateId);
            if (!stateExists)
                throw new Exception("El estado no existe.");

            // 2. Crear la cita base
            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                AppointmentDate = dto.AppointmentDate,
                Reason = dto.Reason,
                Notes = dto.Notes,
                StateId = stateId,
                DepartmenId = departmentId
            };

            // 3. Si vienen horarios -> buscarlos y agregarlos
            if (dto.SchedulesIds is not null && dto.SchedulesIds.Count > 0)
            {
                // Trae solo los que existan
                var schedules = await _context.Schedules
                    .Where(s => dto.SchedulesIds.Contains(s.Id))
                    .ToListAsync();

                // Si quieres, puedes validar que vengan todos:
                if (schedules.Count != dto.SchedulesIds.Count)
                {
                    // aquí puedes lanzar excepción o solo ignorar los que no existan
                    throw new Exception("Uno o más horarios no existen.");
                }

                appointment.schedules = schedules;
            }

            // 4. Guardar
            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();

            return appointment;
        }


        public async Task<bool> UpdateAsync(int id, Appointment appointment)
        {
            var existing = await _context.Appointments.FindAsync(id);
            if (existing == null)
                return false;

            // Actualizar campos
            existing.PatientId = appointment.PatientId;
            existing.DoctorId = appointment.DoctorId;
            existing.AppointmentDate = appointment.AppointmentDate;
            existing.Reason = appointment.Reason;
            existing.Notes = appointment.Notes;
            existing.StateId = appointment.StateId;
            existing.DepartmenId = appointment.DepartmenId;

            // Si en el futuro quieres asociar horarios (Schedule) aquí se haría

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Appointments.FindAsync(id);
            if (existing == null)
                return false;

            _context.Appointments.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        

    }
}