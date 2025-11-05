using Microsoft.AspNetCore.Mvc;
using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;

namespace Sistema_de_Gestión_de_Hospital_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET: api/patients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Patient>>> GetAll()
        {
            var patients = await _patientService.GetAllAsync();
            return Ok(patients);
        }

        // GET: api/patients/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Patient>> GetById(int id)
        {
            var patient = await _patientService.GetByIdAsync(id);
            if (patient == null)
                return NotFound(new { message = "El paciente no existe." });

            return Ok(patient);
        }

        // POST: api/patients
        [HttpPost]
        public async Task<ActionResult<Patient>> Create([FromBody] PatientRequestDtos dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var patient = await _patientService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/patients/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Patient patient)
        {
            if (id != patient.Id)
                return BadRequest(new { message = "El ID del cuerpo no coincide con el de la URL." });

            var updated = await _patientService.UpdateAsync(id, patient);
            if (!updated)
                return NotFound(new { message = "El paciente no existe." });

            return NoContent();
        }

        // DELETE: api/patients/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _patientService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "El paciente no existe." });

            return NoContent();
        }

    }
    }

