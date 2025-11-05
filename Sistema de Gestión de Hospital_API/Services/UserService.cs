using Microsoft.EntityFrameworkCore;
using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;
using Sistema_de_Gestión_de_Hospital_API.Sistema_de_Gestión_de_Hospital_API;

namespace Sistema_de_Gestión_de_Hospital_API.Services
{
    public class UserService : IUserserviService
    {
        private readonly ApplicationdbContext _context;

        public UserService(ApplicationdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                .Include(u => u.State)
                .Include(u => u.UserType)
                .Include(u => u.Department)
                .ToListAsync();
        }
        public async Task<IEnumerable<UserType>> GetAllUsertypeAsync()
        {
            return await _context.UserTypes
                .ToListAsync();
        }
        public async Task<IEnumerable<Department>> GetAllDepartmentAsync()
        {
            return await _context.Departments
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.State)
                .Include(u => u.UserType)
                .Include(u => u.Department)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<Department?> GetByIdDepartmentAsync(int id)
        {
            return await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<User> CreateAsync(UserRequestDto userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto), "Los datos del usuario son obligatorios.");

            // 1. Validar que existan las llaves foráneas usando los IDs que vienen en el DTO
            var stateExists = await _context.States.AnyAsync(s => s.Id == userDto.StateId);
            if (!stateExists)
                throw new Exception("El estado indicado no existe.");

            var userTypeExists = await _context.UserTypes.AnyAsync(t => t.Id == userDto.UserTypeId);
            if (!userTypeExists)
                throw new Exception("El tipo de usuario indicado no existe.");

            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == userDto.DepartmenId);
            if (!departmentExists)
                throw new Exception("El departamento indicado no existe.");

            // (Opcional) Validar correo único
            var emailExists = await _context.Users.AnyAsync(u => u.Email == userDto.Email);
            if (emailExists)
                throw new Exception("Ya existe un usuario con ese correo.");

            // 2. Mapear del DTO a la entidad
            var user = new User
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                Password = userDto.Password,  // aquí normalmente se encripta antes de guardar
                PhoneNumber = userDto.PhoneNumber,
                StateId = userDto.StateId,
                UserTypeId = userDto.UserTypeId,
                DepartmenId = userDto.DepartmenId
            };

            // 3. Guardar en la base de datos
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            // 4. Devolver el usuario ya creado (con Id generado)
            return user;
        }

        public async Task<Department> CreateDepartmentAsync(Department department)
        {
           
           

            // 3. Guardar en la base de datos
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();

            // 4. Devolver el usuario ya creado (con Id generado)
            return department;
        }


        public async Task<bool> UpdateAsync(int id, User user)
        {
            var existing = await _context.Users.FindAsync(id);
            if (existing == null)
                return false;

            // Actualizamos campos básicos
            existing.FirstName = user.FirstName;
            existing.LastName = user.LastName;
            existing.Email = user.Email;
            existing.Password = user.Password; // aquí podrías hashear
            existing.PhoneNumber = user.PhoneNumber;
            existing.StateId = user.StateId;
            existing.UserTypeId = user.UserTypeId;
            existing.DepartmenId = user.DepartmenId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateDepartmentAsync(int id, Department department)
        {
            var existing = await _context.Departments.FindAsync(id);
            if (existing == null)
                return false;

            // Actualizamos campos básicos
            existing.Name = department.Name;
           
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Users.FindAsync(id);
            if (existing == null)
                return false;

            _context.Users.Remove(existing);
            await _context.SaveChangesAsync();
            return true;

        }
        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var existing = await _context.Departments.FindAsync(id);
            if (existing == null)
                return false;

            _context.Departments.Remove(existing);
            await _context.SaveChangesAsync();
            return true;

        }
    }
}