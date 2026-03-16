using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTO;
using WebApplication1.Models;

// Payroll ilə bağlı əməliyyatları icra edən servis
public class PayrollService
{
    private readonly PayrollDbContext _context; // DbContext vasitəsilə database ilə əlaqə

    // Constructor, context-i inject edirik
    public PayrollService(PayrollDbContext context)
    {
        _context = context;
    }

    // Bütün əməkhaqqı məlumatlarını filter-lərlə götürürük
    public async Task<List<EmployeePayroll>> GetAllPayrolls(int? organizationId, int? payrollTypeId, short? year, short? month)
    {
        var query = _context.EmployeePayrolls.AsQueryable(); // EmployeePayroll view-u üzərində query başlanğıcı

        // Filter-lər varsa əlavə edirik
        if (organizationId.HasValue) query = query.Where(x => x.OrganizationId == organizationId);
        if (payrollTypeId.HasValue) query = query.Where(x => x.PayrollTypeId == payrollTypeId);
        if (year.HasValue) query = query.Where(x => x.PayrollYear == year);
        if (month.HasValue) query = query.Where(x => x.PayrollMonth == month);

        return await query.ToListAsync(); // Query-i icra edib nəticəni list şəklində qaytarırıq
    }

    // Database-də olan bütün illəri (PayrollYear) qaytarır
    public async Task<List<short>> GetYears()
    {
        return await _context.EmployeePayrolls
            .Where(x => x.PayrollYear.HasValue) // Null olmayan illəri götürürük
            .Select(x => x.PayrollYear.Value)   // Value-ları alırıq
            .Distinct()                          // Tək-tək təkrarları silirik
            .OrderBy(x => x)                     // Artan sıra ilə sort edirik
            .ToListAsync();                      // List şəklində qaytarırıq
    }

    // Database-də olan bütün ayları (PayrollMonth) qaytarır
    public async Task<List<short>> GetMonths()
    {
        return await _context.EmployeePayrolls
            .Where(x => x.PayrollMonth.HasValue) // Null olmayan ayları götürürük
            .Select(x => x.PayrollMonth.Value)   // Value-ları alırıq
            .Distinct()                          // Təkrarları silirik
            .OrderBy(x => x)                     // Artan sıra ilə sort edirik
            .ToListAsync();                      // List şəklində qaytarırıq
    }

    // Organization-ları tam JSON üçün qaytarır
    public async Task<List<Organization>> GetOrganizations()
    {
        return await _context.EmployeePayrolls
            .Where(x => x.OrganizationId.HasValue && x.OrganizationName != null) // Null olmayanları seçirik
            .Select(x => new Organization
            {
                Id = x.OrganizationId.Value, // Id alırıq
                Name = x.OrganizationName    // Name alırıq
            })
            .Distinct()                       // Təkrarlananları silirik
            .OrderBy(x => x.Name)             // Adlarına görə sort
            .ToListAsync();                   // List şəklində qaytarırıq
    }

    // PayrollType-ları tam JSON üçün qaytarır
    public async Task<List<PayrollType>> GetPayrollTypes()
    {
        return await _context.EmployeePayrolls
            .Where(x => x.PayrollTypeId.HasValue && x.PaytypeName != null) // Null olmayanları götürürük
            .Select(x => new PayrollType
            {
                Id = x.PayrollTypeId.Value, // Id alırıq
                Name = x.PaytypeName        // Adı alırıq
            })
            .Distinct()                      // Təkrarlananları silirik
            .OrderBy(x => x.Name)            // Adlarına görə sort
            .ToListAsync();                  // List şəklində qaytarırıq
    }
   
}