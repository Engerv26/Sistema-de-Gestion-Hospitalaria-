using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;

namespace Sistema_de_Gestión_de_Hospital_API.Services.Interfaces
{
    public interface IUserserviService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(UserRequestDto userDto);
        Task<bool> UpdateAsync(int id, User user);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Department>> GetAllDepartmentAsync();
        Task<IEnumerable<UserType>> GetAllUsertypeAsync();
        Task<Department?> GetByIdDepartmentAsync(int id);
        Task<Department> CreateDepartmentAsync(Department Department);
        Task<bool> UpdateDepartmentAsync(int id, Department Department);
        Task<bool> DeleteDepartmentAsync(int id);
    }
}
