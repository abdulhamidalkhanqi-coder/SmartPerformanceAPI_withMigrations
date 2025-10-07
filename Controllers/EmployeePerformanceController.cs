//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using SmartPerformanceAPI.Dtos;
//using SmartPerformanceAPI.Models;
//using SmartPerformanceAPI.Repositories.Interfaces;
//using SmartPerformanceAPI.Services;


//namespace SmartPerformanceAPI.Controllers
//{
//    //[ApiController]
//    //[Route("api/[controller]")]
//    //public class EmployeePerformanceController : ControllerBase
//    //{
//    //    private readonly IEmployeePerformanceRepository _repo;
//    //    public EmployeePerformanceController(IEmployeePerformanceRepository repo) => _repo = repo;

//    [ApiController]
//    [Route("api/[controller]")]
//    public class EmployeePerformanceController : ControllerBase
//    {
//        private readonly IEmployeePerformanceRepository _repo;
//        private readonly IEmployeeRepository _employeeRepo;
//        private readonly IEmailService _emailService;

//        public EmployeePerformanceController(
//            IEmployeePerformanceRepository repo,
//            IEmployeeRepository employeeRepo,
//            IEmailService emailService)
//        {
//            _repo = repo;
//            _employeeRepo = employeeRepo;
//            _emailService = emailService;
//        }

//    // ... »«ﬁÌ «·√ﬂ‘‰“ Â‰«




//        [HttpGet]
//        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetById(int id)
//        {
//            var p = await _repo.GetByIdAsync(id);
//            if (p == null) return NotFound();
//            return Ok(p);
//        }

//        [HttpGet("by-employee/{employeeId}")]
//        public async Task<IActionResult> GetByEmployee(int employeeId)
//        {
//            var items = await _repo.GetByEmployeeIdAsync(employeeId);
//            return Ok(items);
//        }

//        //[HttpPost]
//        //public async Task<IActionResult> Create(EmployeePerformance perf)
//        //{
//        //    await _repo.AddAsync(perf);
//        //    return CreatedAtAction(nameof(GetById), new { id = perf.Id }, perf);
//        //}

//        //[HttpPost]
//        //public async Task<IActionResult> Create([FromBody] CreateEmployeePerformanceDto dto)
//        //{
//        //    var perf = new EmployeePerformance
//        //    {
//        //        EmployeeId = dto.EmployeeId,
//        //        MetricId = dto.MetricId,
//        //        Score = dto.Score,
//        //        EvaluationDate = DateTime.UtcNow
//        //    };

//        //    await _repo.AddAsync(perf);

//        //    // Â‰« ‰—Ã⁄ ‰›” «·‹ dto ›ﬁÿ
//        //    return Ok(new
//        //    {
//        //        dto.EmployeeId,
//        //        dto.MetricId,
//        //        dto.Score
//        //    });
//        //}

//        [HttpPost]
//        public async Task<IActionResult> Create([FromBody] CreateEmployeePerformanceDto dto)
//        {
//            //  Õﬁﬁ „‰ ÊÃÊœ «·„ÊŸ›
//            var employee = await _repo.GetByIdAsync(dto.EmployeeId);
//            if (employee == null)
//                return NotFound(new { message = $"Employee with ID {dto.EmployeeId} not found" });

//            //  Õﬁﬁ „‰ ÊÃÊœ «·„⁄Ì«—
//            var metric = await _repo.GetByIdAsync(dto.MetricId);
//            if (metric == null)
//                return NotFound(new { message = $"Metric with ID {dto.MetricId} not found" });

//            // ≈–« „ÊÃÊœÌ‰° ‰‰‘∆ «·√œ«¡
//            var perf = new EmployeePerformance
//            {
//                EmployeeId = dto.EmployeeId,
//                MetricId = dto.MetricId,
//                Score = dto.Score,
//                EvaluationDate = DateTime.UtcNow
//            };

//            await _repo.AddAsync(perf);

//            // ‰—Ã⁄ «·ﬁÌ„ «··Ì «‰÷«› 
//            return Ok(new
//            {
//                dto.EmployeeId,
//                dto.MetricId,
//                dto.Score
//            });
//        }

//        //[HttpPost("send-performance")]
//        //public IActionResult SendPerformance([FromBody] CreateEmployeePerformanceDto dto)
//        //{
//        //    var employee = _context.Employees.FirstOrDefault(e => e.Id == dto.EmployeeId);
//        //    if (employee == null)
//        //        return NotFound("Employee not found");

//        //    string subject = $"Performance Review for {employee.Name}";
//        //    string body = $"Hello {employee.Name},\n\nYour performance evaluation:\n{employee.PerformanceText}";

//        //    _emailService.SendEmail(employee.Email, subject, body);

//        //    return Ok("Performance email sent successfully!");
//        //}



//        [HttpPut("{id}")]
//        public async Task<IActionResult> Update(int id, EmployeePerformance perf)
//        {
//            if (id != perf.Id)
//                return BadRequest();

//            var existing = await _repo.GetByIdAsync(id);
//            if (existing == null)
//                return NotFound(new { message = $"EmployeePerformance with ID {id} not found" });

//            await _repo.UpdateAsync(perf);
//            return NoContent();
//        }


//        //[HttpDelete("{id}")]
//        //public async Task<IActionResult> Delete(int id)
//        //{
//        //    await _repo.DeleteAsync(id);
//        //    return NoContent();
//        //}

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var existing = await _repo.GetByIdAsync(id);
//            if (existing == null)
//                return NotFound(new { message = $"EmployeePerformance with ID {id} not found" });

//            await _repo.DeleteAsync(id);
//            return NoContent();
//        }


//        //[HttpGet("final-score/{employeeId}")]
//        //public async Task<IActionResult> GetFinalScore(int employeeId)
//        //{
//        //    var performances = await _repo.GetByEmployeeIdAsync(employeeId);

//        //    if (!performances.Any())
//        //        return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

//        //    double totalWeight = performances.Sum(p => p.Metric!.Weight);
//        //    double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);

//        //    double finalScore = (weightedScore / totalWeight) * 100;

//        //    return Ok(new
//        //    {
//        //        EmployeeId = employeeId,
//        //        FinalScore = finalScore
//        //    });
//        //}

//        //    [HttpGet("final-score/{employeeId}")]
//        //    public async Task<IActionResult> GetFinalScore(int employeeId, [FromServices] IEmailService emailService)
//        //    {
//        //        var employee = await _context.Employees.FindAsync(employeeId);
//        //        if (employee == null)
//        //            return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

//        //        var performances = await _context.EmployeePerformances
//        //            .Include(ep => ep.Metric)
//        //            .Where(ep => ep.EmployeeId == employeeId)
//        //            .ToListAsync();

//        //        if (!performances.Any())
//        //            return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

//        //        double totalWeight = performances.Sum(p => p.Metric!.Weight);
//        //        double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
//        //        double finalScore = (weightedScore / totalWeight) * 100;

//        //        // ?? ≈—”«· «·»—Ìœ «·≈·ﬂ —Ê‰Ì
//        //        string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
//        //        string body = $@"
//        //    „—Õ»« {employee.FullName},<br/>
//        //    ·ﬁœ  „ Õ”«»  ﬁÌÌ„ﬂ «·√ŒÌ—:<br/><br/>
//        //    «·‰ ÌÃ… «·‰Â«∆Ì…: <b>{finalScore:F2}%</b><br/><br/>
//        //    „⁄«ÌÌ—ﬂ:<br/>
//        //    {string.Join("<br/>", performances.Select(p => $"{p.Metric!.MetricName}: {p.Score}/5"))}
//        //";

//        //        await emailService.SendEmailAsync(employee.Email, subject, body);

//        //        return Ok(new
//        //        {
//        //            EmployeeId = employeeId,
//        //            FinalScore = finalScore
//        //        });
//        //    }

//        //        [HttpGet("final-score/{employeeId}")]
//        //public async Task<IActionResult> GetFinalScore(int employeeId)
//        //{
//        //    var employee = await _employeeRepo.GetByIdAsync(employeeId);
//        //    if (employee == null)
//        //        return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

//        //    var performances = await _repo.GetByEmployeeIdAsync(employeeId);

//        //    if (!performances.Any())
//        //        return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

//        //    double totalWeight = performances.Sum(p => p.Metric!.Weight);
//        //    double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
//        //    double finalScore = (weightedScore / totalWeight) * 100;

//        //    // ?? ≈—”«· «·»—Ìœ «·≈·ﬂ —Ê‰Ì
//        //    string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
//        //    string body = $@"
//        //        „—Õ»« {employee.FullName},<br/>
//        //        ·ﬁœ  „ Õ”«»  ﬁÌÌ„ﬂ «·√ŒÌ—:<br/><br/>
//        //        «·‰ ÌÃ… «·‰Â«∆Ì…: <b>{finalScore:F2}%</b><br/><br/>
//        //        „⁄«ÌÌ—ﬂ:<br/>
//        //        {string.Join("<br/>", performances.Select(p => $"{p.Metric!.MetricName}: {p.Score}/5"))}";


//        //    await _emailService.SendEmailAsync(employee.Email, subject, body);

//        //    return Ok(new
//        //    {
//        //        EmployeeId = employeeId,
//        //        FinalScore = finalScore
//        //    });

//        //        [HttpGet("final-score/{employeeId}")]
//        //        public async Task<IActionResult> GetFinalScore(int employeeId)
//        //        {
//        //            var employee = await _employeeRepo.GetByIdAsync(employeeId);
//        //            if (employee == null)
//        //                return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

//        //            var performances = await _repo.GetByEmployeeIdAsync(employeeId);

//        //            if (!performances.Any())
//        //                return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

//        //            double totalWeight = performances.Sum(p => p.Metric!.Weight);
//        //            double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
//        //            double finalScore = (weightedScore / totalWeight) * 100;

//        //            // ≈⁄œ«œ «·—”«·… ﬂ‰’ ⁄«œÌ
//        //            string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
//        //            string body =
//        //        $@"„—Õ»« {employee.FullName},

//        //·ﬁœ  „ Õ”«»  ﬁÌÌ„ﬂ «·√ŒÌ—:

//        //«·‰ ÌÃ… «·‰Â«∆Ì…: {finalScore:F2}%

//        //„⁄«ÌÌ—ﬂ:
//        //{string.Join(Environment.NewLine, performances.Select(p => $"{p.Metric!.MetricName}: {p.Score}/5"))}

//        //„⁄  ÕÌ«  «·≈œ«—….";

//        //            // ≈—”«· «·»—Ìœ ﬂ‰’ (Text)
//        //            await _emailService.SendEmailAsync(employee.Email, subject, body);

//        //            return Ok(new
//        //            {
//        //                EmployeeId = employeeId,
//        //                FinalScore = finalScore
//        //            });

//        //[HttpGet("final-score/{employeeId}")]
//        //public async Task<IActionResult> GetFinalScore(int employeeId, [FromQuery] string email)
//        //{
//        //    if (string.IsNullOrWhiteSpace(email))
//        //        return BadRequest("Receiver email is required.");

//        //    var employee = await _employeeRepo.GetByIdAsync(employeeId);
//        //    if (employee == null)
//        //        return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

//        //    var performances = await _repo.GetByEmployeeIdAsync(employeeId);

//        //    if (!performances.Any())
//        //        return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

//        //    double totalWeight = performances.Sum(p => p.Metric!.Weight);
//        //    double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
//        //    double finalScore = (weightedScore / totalWeight) * 100;

//        //    // ≈—”«· «·»—Ìœ »«” Œœ«„ «·≈Ì„Ì· «·„œŒ· ÌœÊÌ
//        //    string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
//        //    string body = $@"
//        //„—Õ»« {employee.FullName},<br/>
//        //·ﬁœ  „ Õ”«»  ﬁÌÌ„ﬂ «·√ŒÌ—:<br/><br/>
//        //«·‰ ÌÃ… «·‰Â«∆Ì…: <b>{finalScore:F2}%</b><br/><br/>
//        //„⁄«ÌÌ—ﬂ:<br/>
//        //{string.Join("<br/>", performances.Select(p => $"{p.Metric!.MetricName}: {p.Score}/5"))}";

//        //    await _emailService.SendEmailAsync(email, subject, body);

//        //    return Ok(new
//        //    {
//        //        EmployeeId = employeeId,
//        //        FinalScore = finalScore
//        //    });
//        //}

//        //[HttpGet("final-score/{employeeId}")]
//        //public async Task<IActionResult> GetFinalScore(int employeeId, [FromQuery] string email)
//        //{
//        //    if (string.IsNullOrWhiteSpace(email))
//        //        return BadRequest("Receiver email is required.");

//        //    var employee = await _employeeRepo.GetByIdAsync(employeeId);
//        //    if (employee == null)
//        //        return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

//        //    var performances = await _repo.GetByEmployeeIdAsync(employeeId);

//        //    if (!performances.Any())
//        //        return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

//        //    double totalWeight = performances.Sum(p => p.Metric!.Weight);
//        //    double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
//        //    double finalScore = (weightedScore / totalWeight) * 100;

//        //    // —”«·… ‰’Ì… (Plain Text)
//        //    string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
//        //    string body = $@"
//        //        „—Õ»« {employee.FullName},
//        //        ·ﬁœ  „ Õ”«»  ﬁÌÌ„ﬂ «·√ŒÌ—:

//        //        «·‰ ÌÃ… «·‰Â«∆Ì…: {finalScore:F2}%

//        //        „⁄«ÌÌ—ﬂ:
//        //        {string.Join("\n", performances.Select(p => $"{p.Metric!.MetricName}: {p.Score}/5"))}";

//        //    await _emailService.SendEmailAsync(email, subject, body);

//        //    return Ok(new
//        //    {
//        //        EmployeeId = employeeId,
//        //        FinalScore = finalScore
//        //    });
//        //}


//        [HttpGet("final-score/{employeeId}")]
//        public async Task<IActionResult> GetFinalScore(int employeeId, [FromQuery] string email)
//        {
//            if (string.IsNullOrWhiteSpace(email))
//                return BadRequest("Receiver email is required.");

//            var employee = await _employeeRepo.GetByIdAsync(employeeId);
//            if (employee == null)
//                return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

//            var performances = await _repo.GetByEmployeeIdAsync(employeeId);

//            if (!performances.Any())
//                return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

//            double totalWeight = performances.Sum(p => p.Metric!.Weight);
//            double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
//            double finalScore = (weightedScore / totalWeight) * 100;

//            //  Ê·Ìœ „·› Excel
//            using var workbook = new ClosedXML.Excel.XLWorkbook();
//            var worksheet = workbook.Worksheets.Add("Employee Performance");

//            // «·⁄‰«ÊÌ‰
//            worksheet.Cell(1, 1).Value = "Employee Name";
//            worksheet.Cell(1, 2).Value = "Metric";
//            worksheet.Cell(1, 3).Value = "Score";
//            worksheet.Cell(1, 4).Value = "Weight";

//            // «·»Ì«‰« 
//            int row = 2;
//            foreach (var p in performances)
//            {
//                worksheet.Cell(row, 1).Value = employee.FullName;
//                worksheet.Cell(row, 2).Value = p.Metric!.MetricName;
//                worksheet.Cell(row, 3).Value = p.Score;
//                worksheet.Cell(row, 4).Value = p.Metric.Weight;
//                row++;
//            }

//            // «·‰ ÌÃ… «·‰Â«∆Ì…
//            worksheet.Cell(row + 1, 2).Value = "Final Score";
//            worksheet.Cell(row + 1, 3).Value = $"{finalScore:F2}%";

//            // Õ›Ÿ «·„·› ›Ì MemoryStream
//            using var stream = new MemoryStream();
//            workbook.SaveAs(stream);
//            var fileBytes = stream.ToArray();

//            // ≈—”«· «·≈Ì„Ì· „⁄ «·„—›ﬁ
//            string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
//            string body = $"„—Õ»« {employee.FullName},\n\n Ãœ ›Ì «·„—›ﬁ „·› Excel ÌÕ ÊÌ ⁄·Ï  ›«’Ì·  ﬁÌÌ„ﬂ.";
//            await _emailService.SendEmailWithAttachmentAsync(email, subject, body, fileBytes, "PerformanceReport.xlsx");

//            return Ok(new
//            {
//                EmployeeId = employeeId,
//                FinalScore = finalScore,
//                Message = "Excel report sent successfully."
//            });
//        }


//    }


//}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPerformanceAPI.Data;
using SmartPerformanceAPI.Dtos;
using SmartPerformanceAPI.Models;
using SmartPerformanceAPI.Repositories.Interfaces;
using SmartPerformanceAPI.Services;
using System.IO;

namespace SmartPerformanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeePerformanceController : ControllerBase
    {
        private readonly IEmployeePerformanceRepository _repo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly AppDbContext _context; // ·«” Œœ«„ PerformanceMetrics
        private readonly IEmailService _emailService;

        public EmployeePerformanceController(
            IEmployeePerformanceRepository repo,
            IEmployeeRepository employeeRepo,
            AppDbContext context,
            IEmailService emailService)
        {
            _repo = repo;
            _employeeRepo = employeeRepo;
            _context = context;
            _emailService = emailService;
        }

        // GET: api/EmployeePerformance
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

        // GET: api/EmployeePerformance/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var perf = await _repo.GetByIdAsync(id);
            if (perf == null) return NotFound($"EmployeePerformance with ID {id} not found");
            return Ok(perf);
        }

        // GET: api/EmployeePerformance/by-employee/5
        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var items = await _repo.GetByEmployeeIdAsync(employeeId);
            return Ok(items);
        }

        // POST: api/EmployeePerformance
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeePerformanceDto dto)
        {
            //  Õﬁﬁ „‰ ÊÃÊœ «·„ÊŸ›
            var employee = await _employeeRepo.GetByIdAsync(dto.EmployeeId);
            if (employee == null)
                return NotFound($"Employee with ID {dto.EmployeeId} not found");

            //  Õﬁﬁ „‰ ÊÃÊœ «·„⁄Ì«—
            var metric = await _context.PerformanceMetrics.FindAsync(dto.MetricId);
            if (metric == null)
                return NotFound($"Metric with ID {dto.MetricId} not found");

            // ≈‰‘«¡ «·√œ«¡
            var perf = new EmployeePerformance
            {
                EmployeeId = dto.EmployeeId,
                MetricId = dto.MetricId,
                Score = dto.Score,
                EvaluationDate = DateTime.UtcNow
            };

            await _repo.AddAsync(perf);

            return Ok(perf); // ≈—Ã«⁄ «·ﬂ«∆‰ «·ﬂ«„· »⁄œ «·≈÷«›…
        }

        // PUT: api/EmployeePerformance/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EmployeePerformance perf)
        {
            if (id != perf.Id) return BadRequest();

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound($"EmployeePerformance with ID {id} not found");

            await _repo.UpdateAsync(perf);
            return NoContent();
        }

        // DELETE: api/EmployeePerformance/5
        [HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var deleted = await _repo.DeleteAsync(id);
        //    if (!deleted)
        //        return NotFound($"EmployeePerformance with ID {id} not found");

        //    return NoContent();
        //}
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"EmployeePerformance with ID {id} not found" });

            await _repo.DeleteAsync(id);
            return NoContent();
        }

        // GET: api/EmployeePerformance/final-score/5?email=test@example.com
        //[HttpGet("final-score/{employeeId}")]
        //public async Task<IActionResult> GetFinalScore(int employeeId, [FromQuery] string email)
        //{
        //    if (string.IsNullOrWhiteSpace(email))
        //        return BadRequest("Receiver email is required.");

        //    var employee = await _employeeRepo.GetByIdAsync(employeeId);
        //    if (employee == null)
        //        return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

        //    var performances = await _repo.GetByEmployeeIdAsync(employeeId);
        //    if (!performances.Any())
        //        return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

        //    double totalWeight = performances.Sum(p => p.Metric!.Weight);
        //    double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
        //    double finalScore = (weightedScore / totalWeight) * 100;

        //    //  Ê·Ìœ „·› Excel
        //    using var workbook = new ClosedXML.Excel.XLWorkbook();
        //    var worksheet = workbook.Worksheets.Add("Employee Performance");

        //    worksheet.Cell(1, 1).Value = "Employee Name";
        //    worksheet.Cell(1, 2).Value = "Metric";
        //    worksheet.Cell(1, 3).Value = "Score";
        //    worksheet.Cell(1, 4).Value = "Weight";

        //    int row = 2;
        //    foreach (var p in performances)
        //    {
        //        worksheet.Cell(row, 1).Value = employee.FullName;
        //        worksheet.Cell(row, 2).Value = p.Metric!.MetricName;
        //        worksheet.Cell(row, 3).Value = p.Score;
        //        worksheet.Cell(row, 4).Value = p.Metric.Weight;
        //        row++;
        //    }

        //    worksheet.Cell(row + 1, 2).Value = "Final Score";
        //    worksheet.Cell(row + 1, 3).Value = $"{finalScore:F2}%";

        //    using var stream = new MemoryStream();
        //    workbook.SaveAs(stream);
        //    var fileBytes = stream.ToArray();

        //    string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
        //    string body = $"„—Õ»« {employee.FullName},\n\n Ãœ ›Ì «·„—›ﬁ „·› Excel ÌÕ ÊÌ ⁄·Ï  ›«’Ì·  ﬁÌÌ„ﬂ.";

        //    await _emailService.SendEmailWithAttachmentAsync(email, subject, body, fileBytes, "PerformanceReport.xlsx");

        //    return Ok(new
        //    {
        //        EmployeeId = employeeId,
        //        FinalScore = finalScore,
        //        Message = "Excel report sent successfully."
        //    });
        //}


        [HttpGet("final-score/{employeeId}")]
        public async Task<IActionResult> GetFinalScore(int employeeId, [FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Receiver email is required.");

            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null)
                return NotFound("«·„ÊŸ› €Ì— „ÊÃÊœ.");

            var performances = await _repo.GetByEmployeeIdAsync(employeeId);
            if (!performances.Any())
                return NotFound("·« ÌÊÃœ  ﬁÌÌ„«  ·Â–« «·„ÊŸ›.");

            double totalWeight = performances.Sum(p => p.Metric!.Weight);
            double weightedScore = performances.Sum(p => (p.Score / 5.0) * p.Metric!.Weight);
            double finalScore = (weightedScore / totalWeight) * 100;

            //  Ê·Ìœ „·› Excel
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Employee Performance");

            worksheet.Cell(1, 1).Value = "Employee Name";
            worksheet.Cell(1, 2).Value = "Metric";
            worksheet.Cell(1, 3).Value = "Score";
            worksheet.Cell(1, 4).Value = "Weight";

            int row = 2;
            foreach (var p in performances)
            {
                worksheet.Cell(row, 1).Value = employee.FullName;
                worksheet.Cell(row, 2).Value = p.Metric!.MetricName;
                worksheet.Cell(row, 3).Value = p.Score;
                worksheet.Cell(row, 4).Value = p.Metric.Weight;
                row++;
            }

            worksheet.Cell(row + 1, 2).Value = "Final Score";
            worksheet.Cell(row + 1, 3).Value = $"{finalScore:F2}%";

            // Save Excel to disk in the app folder
            string folder = AppContext.BaseDirectory; // The app folder
            string filePath = Path.Combine(folder, "PerformanceReport.xlsx");
            workbook.SaveAs(filePath); // Save to disk

            // Read the saved file as bytes
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            string subject = "‰ ÌÃ…  ﬁÌÌ„ﬂ «·ÊŸÌ›Ì";
            string body = $"„—Õ»« {employee.FullName},\n\n Ãœ ›Ì «·„—›ﬁ „·› Excel ÌÕ ÊÌ ⁄·Ï  ›«’Ì·  ﬁÌÌ„ﬂ.";

            // Send email with attachment
            await _emailService.SendEmailWithAttachmentAsync(email, subject, body, fileBytes, "PerformanceReport.xlsx");

            return Ok(new
            {
                EmployeeId = employeeId,
                FinalScore = finalScore,
                Message = $"Excel report saved to {filePath} and sent successfully."
            });
        }



    }
}







