using Microsoft.AspNetCore.Mvc;
using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;

namespace Sistema_de_Gestión_de_Hospital_API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // GET: api/appointments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Appointment>>> GetAll()
        {
            var appointments = await _appointmentService.GetAllAsync();
            return Ok(appointments);
        }
		// GET: api/appointments
		[HttpGet("Schedule")]
		public async Task<ActionResult<IEnumerable<Appointment>>> GetAllSchedule()
		{
			var appointments = await _appointmentService.GeSchedueltAllAsync();
			return Ok(appointments);
		}
		// GET: api/appointments/5
		[HttpGet("{id:int}")]
        public async Task<ActionResult<Appointment>> GetById(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);
            if (appointment == null)
                return NotFound(new { message = "La cita no existe." });

            return Ok(appointment);
        }

        // POST: api/appointments
        [HttpPost]
        public async Task<ActionResult<Appointment>> Create([FromBody] AppointmentDtos dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _appointmentService.CreateAsync(dto);
                // devuelve 201 con la ruta al recurso
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                // aquí puedes mapear tus excepciones personalizadas
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/appointments/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Appointment appointment)
        {
            if (id != appointment.Id)
                return BadRequest(new { message = "El ID de la URL no coincide con el del cuerpo." });

            var updated = await _appointmentService.UpdateAsync(id, appointment);
            if (!updated)
                return NotFound(new { message = "La cita no existe." });

            return NoContent();
        }

        // DELETE: api/appointments/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _appointmentService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "La cita no existe." });

            return NoContent();

        }
    }
}