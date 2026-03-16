using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTO;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    // Payroll ilə bağlı API endpoint-ləri tutaq controller
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly PayrollService _payrollService; // Business logic layer
        private readonly SalarySerivces _salaryService;

        // Constructor, PayrollService inject edirik
        public PayrollController(PayrollService service,SalarySerivces salary)
        {


            _payrollService = service;
            _salaryService = salary;

        }

        // GET api/Payroll/GetPayrolls
        // Filter-lərlə əməkhaqqı məlumatlarını qaytarır
        [HttpGet("GetPayrolls")]
        public async Task<IActionResult> GetPayrolls(
            [FromQuery] int? organizationId = 2, // Query string-dən organization filter
            [FromQuery] int? payrollTypeId = 1,  // Query string-dən payrollType filter
            [FromQuery] short? year = 2026,      // Query string-dən year filter
            [FromQuery] short? month = 2)       // Query string-dən month filter
        {
            var payrolls = await _payrollService.GetAllPayrolls(organizationId, payrollTypeId, year, month);
            return Ok(payrolls); // JSON formatında client-a qaytarır
        }

        // GET api/Payroll/GetYears
        // Filter üçün dropdown-da istifadə ediləcək illəri qaytarır
        [HttpGet("GetYears")]
        public async Task<ActionResult<List<short>>> GetYears()
        {
            var years = await _payrollService.GetYears();
            return Ok(years);
        }

        // GET api/Payroll/GetMonths
        // Filter üçün dropdown-da istifadə ediləcək ayları qaytarır
        [HttpGet("GetMonths")]
        public async Task<ActionResult<List<short>>> GetMonths()
        {
            var months = await _payrollService.GetMonths();
            return Ok(months);
        }

        // GET api/Payroll/GetOrganizations
        // Filter üçün dropdown-da istifadə ediləcək organization-ları qaytarır
        [HttpGet("GetOrganizations")]
        public async Task<ActionResult<List<string>>> GetOrganizations()
        {
            var orgs = await _payrollService.GetOrganizations();
            return Ok(orgs);
        }

        // GET api/Payroll/GetPayrollTypes
        // Filter üçün dropdown-da istifadə ediləcək PayrollType-ları qaytarır
        [HttpGet("GetPayrollTypes")]
        public async Task<ActionResult<List<string>>> GetPayrollTypes()
        {
            var types = await _payrollService.GetPayrollTypes();
            return Ok(types);
        }
        [HttpPost]
        public async Task<IActionResult> AddSalary([FromBody] List<EmployeeSalaryDto> dtos)
        {
            try
            {
                await _salaryService.AddEmployeeSalariesAsync(dtos);
                return Ok(new { message = "Salarylər dəyişdirildi" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}