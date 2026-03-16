using WebApplication1.DTO;

namespace WebApplication1.Services
{
    public interface ISalaryService
    {
        Task AddEmployeeSalariesAsync(List<EmployeeSalaryDto> dto);
    }
}
