using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;

namespace Sistema_de_Gestión_de_Hospital_API.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
		Task<IEnumerable<Schedule>> GeSchedueltAllAsync();
		Task<Appointment?> GetByIdAsync(int id);
        Task<Appointment> CreateAsync(AppointmentDtos dto);
        Task<bool> UpdateAsync(int id, Appointment appointment);
        Task<bool> DeleteAsync(int id);
    }
}
