using Microsoft.EntityFrameworkCore;
using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;
using Sistema_de_Gestión_de_Hospital_API.Sistema_de_Gestión_de_Hospital_API;

namespace Sistema_de_Gestión_de_Hospital_API.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationdbContext _context;

        public PatientService(ApplicationdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _context.Patients
                .Include(p => p.State)
                .Include(p => p.appointments)
                .ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .Include(p => p.State)
                .Include(p => p.appointments)
                    .ThenInclude(a => a.State)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Patient> CreateAsync(PatientRequestDtos dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Los datos del paciente son obligatorios.");

            // 1. Validar estado
            var stateExists = await _context.States.AnyAsync(s => s.Id == dto.StateId);
            if (!stateExists)
                throw new Exception("El estado indicado no existe.");

            // 2. (Opcional) Validar que no se repita cédula o correo
            if (!string.IsNullOrWhiteSpace(dto.Identification))
            {
                var idExists = await _context.Patients
                    .AnyAsync(p => p.Identification == dto.Identification);
                if (idExists)
                    throw new Exception("Ya existe un paciente con esa identificación.");
            }

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var emailExists = await _context.Patients
                    .AnyAsync(p => p.Email == dto.Email);
                if (emailExists)
                    throw new Exception("Ya existe un paciente con ese correo.");
            }

            // 3. Mapear DTO → Entidad
            var patient = new Patient
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Identification = dto.Identification,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                StateId = dto.StateId
            };

            // 4. Guardar
            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();

            return patient;
        }
       

        public async Task<bool> UpdateAsync(int id, Patient patient)
        {
            var existing = await _context.Patients.FindAsync(id);
            if (existing == null)
                return false;

            // Actualizar campos
            existing.FirstName = patient.FirstName;
            existing.LastName = patient.LastName;
            existing.Identification = patient.Identification;
            existing.DateOfBirth = patient.DateOfBirth;
            existing.Gender = patient.Gender;
            existing.Address = patient.Address;
            existing.PhoneNumber = patient.PhoneNumber;
            existing.Email = patient.Email;
            existing.StateId = patient.StateId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Patients.FindAsync(id);
            if (existing == null)
                return false;

            _context.Patients.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
}   }
