using Microsoft.AspNetCore.Mvc;
using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Models.DTOS;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;

namespace Sistema_de_Gestión_de_Hospital_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserserviService _userService;

        public UserController(IUserserviService userService)
        {
            _userService = userService;
        }

        // GET: api/user
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        // GET: api/user/UserType
        [HttpGet("UserType")]
        public async Task<IActionResult> GetUsertypeAll()
        {
            var userTypes = await _userService.GetAllUsertypeAsync();
            return Ok(userTypes);
        }

        // GET: api/user/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // POST: api/user
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserRequestDto user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _userService.CreateAsync(user);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/user/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _userService.UpdateAsync(id, user);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/user/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _userService.DeleteAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // ========== DEPARTAMENTOS ==========

        // GET: api/user/Departmen
        [HttpGet("Departmen")]
        public async Task<IActionResult> GetDepatmentAll()
        {
            var departments = await _userService.GetAllDepartmentAsync();
            return Ok(departments);
        }

        // GET: api/user/Department/5
        [HttpGet("Department/{id:int}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await _userService.GetByIdDepartmentAsync(id);
            if (department == null)
                return NotFound();

            return Ok(department);
        }

        // POST: api/user/Department
        [HttpPost("Department")]
        public async Task<IActionResult> CreateDepartmen([FromBody] Department department)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _userService.CreateDepartmentAsync(department);
                return CreatedAtAction(nameof(GetDepartmentById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/user/Department/5
        [HttpPut("Department/{id:int}")]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] Department department)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _userService.UpdateDepartmentAsync(id, department);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/user/Department/5
        [HttpDelete("Department/{id:int}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var success = await _userService.DeleteDepartmentAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
