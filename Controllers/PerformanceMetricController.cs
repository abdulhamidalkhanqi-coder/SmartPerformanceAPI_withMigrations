using Microsoft.AspNetCore.Mvc;
using SmartPerformanceAPI.Models;
using SmartPerformanceAPI.Repositories.Interfaces;

namespace SmartPerformanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceMetricController : ControllerBase
    {
        private readonly IPerformanceMetricRepository _repo;
        public PerformanceMetricController(IPerformanceMetricRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var m = await _repo.GetByIdAsync(id);
            if (m == null) return NotFound();
            return Ok(m);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PerformanceMetric metric)
        {
            await _repo.AddAsync(metric);
            return CreatedAtAction(nameof(GetById), new { id = metric.Id }, metric);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PerformanceMetric metric)
        {
            if (id != metric.Id) return BadRequest();
            await _repo.UpdateAsync(metric);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}
