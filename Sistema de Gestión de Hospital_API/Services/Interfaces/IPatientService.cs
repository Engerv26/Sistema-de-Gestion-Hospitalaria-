using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;

namespace Sistema_de_Gestión_de_Hospital_API.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<Patient?> GetByIdAsync(int id);
        Task<Patient> CreateAsync(PatientRequestDtos dto);
        Task<bool> UpdateAsync(int id, Patient patient);
        Task<bool> DeleteAsync(int id);
    }
}
