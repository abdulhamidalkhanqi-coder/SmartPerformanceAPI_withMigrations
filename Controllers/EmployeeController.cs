using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPerformanceAPI.Data;
using SmartPerformanceAPI.Dtos;
using SmartPerformanceAPI.Models;
using SmartPerformanceAPI.Repositories.Interfaces;
using System.Net;
using System.Net.Mail;

namespace SmartPerformanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IEmailService _emailService;
       


        //public EmployeeController(IEmployeeRepository employeeRepository) => _employeeRepository = employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository, IEmailService emailService)
        {
            _employeeRepository = employeeRepository;
            _emailService = emailService;

        }


        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _employeeRepository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _employeeRepository.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            await _employeeRepository.AddAsync(employee);
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            if (id != employee.Id) return BadRequest();
            await _employeeRepository.UpdateAsync(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _employeeRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("send-performance")]
        public async Task<IActionResult> SendPerformance([FromBody] CreateEmployeePerformanceDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.PerformanceText))
            {
                return BadRequest(new { Message = "All fields are required." });
            }

            try
            {
                // Â‰« Ì—”· «·‰’ ﬂ‹ Text √Ê HTML
                await _emailService.SendEmailAsync(
                    dto.Email,
                    "Employee Performance Report",
                    $"Hello {dto.Name},\n\n{dto.PerformanceText}" // ? ‰’ ⁄«œÌ
                                                                  // √Ê HTML ·Ê  Õ»: $"<p>Hello {dto.Name},</p><p>{dto.PerformanceText}</p>"
                );

                return Ok(new { Message = "Email sent successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error sending email.", Details = ex.Message });
            }
        }


    }
}


