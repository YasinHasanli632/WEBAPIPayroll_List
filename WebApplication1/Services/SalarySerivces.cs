using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApplication1.Data;
using WebApplication1.DTO;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class SalarySerivces : ISalaryService
    {
        private readonly PayrollDbContext _context;

        public SalarySerivces(PayrollDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployeeSalariesAsync(List<EmployeeSalaryDto> dtos)
        {
            if (dtos == null || !dtos.Any())
                throw new Exception("Göndərilən maaş siyahısı boşdur");

            int componentId = await _context.PayComponents
                .Where(x => x.ShortName == "MVAZIFA")
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (componentId == 0)
                throw new Exception("MVAZIFA component tapılmadı");

            foreach (var dto in dtos)
            {
                short month = (short)dto.Date.Month;
                short year = (short)dto.Date.Year;

                // Həmin ay üçün payroll varmı?
                var payroll = await _context.PayPayrolls
                    .FirstOrDefaultAsync(x =>
                        x.EmployeeId == dto.EmployeeId &&
                        x.Month == month &&
                        x.Year == year);

                // MVAZIFA detail-i olan ən son payroll-u referans kimi tapırıq
                var referencePayroll = await (
                    from p in _context.PayPayrolls
                    join d in _context.PayPayrollDetails on p.Id equals d.PayrollId
                    where p.EmployeeId == dto.EmployeeId
                          && d.ComponentId == componentId
                    orderby p.Year descending, p.Month descending, p.Id descending
                    select p
                ).FirstOrDefaultAsync();

                if (referencePayroll == null)
                    throw new Exception(
                        $"Bu işçi üçün MVAZIFA detail olan referans payroll tapılmadı. EmployeeId: {dto.EmployeeId}, ComponentId: {componentId}");

                // Əgər həmin ay üçün payroll yoxdursa, referans payroll-dan clone et
                if (payroll == null)
                {
                    long newPayrollId = (await _context.PayPayrolls.MaxAsync(x => (long?)x.Id) ?? 0) + 1;

                    try
                    {
                        await ClonePayrollFromReferenceAsync(
                            referencePayroll.Id,
                            newPayrollId,
                            year,
                            month);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(
                            $"Payroll yaratmaq olmadı. EmployeeId: {dto.EmployeeId}, Month: {month}, Year: {year}. {ex.Message}");
                    }

                    payroll = await _context.PayPayrolls
                        .FirstOrDefaultAsync(x => x.Id == newPayrollId);

                    if (payroll == null)
                        throw new Exception($"Yeni payroll yaradıldı amma oxunmadı. PayrollId: {newPayrollId}");
                }

                // Yeni və ya mövcud payroll üçün MVAZIFA detail varmı?
                bool detailExists = await _context.PayPayrollDetails
                    .AnyAsync(x =>
                        x.PayrollId == payroll.Id &&
                        x.ComponentId == componentId);

                if (!detailExists)
                {
                    try
                    {
                        await ClonePayrollDetailFromReferenceAsync(
                            referencePayroll.Id,
                            payroll.Id,
                            componentId,
                            dto.SalaryAmount);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(
                            $"Payroll detail insert olunmadı. PayrollId: {payroll.Id}, EmployeeId: {dto.EmployeeId}, Month: {month}, Year: {year}. {ex.Message}");
                    }
                }
                else
                {
                    try
                    {
                        await UpdatePayrollDetailAmountAsync(
                            payroll.Id,
                            componentId,
                            dto.SalaryAmount);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(
                            $"Payroll detail update olunmadı. PayrollId: {payroll.Id}, EmployeeId: {dto.EmployeeId}, Month: {month}, Year: {year}. {ex.Message}");
                    }
                }
            }
        }

        private async Task ClonePayrollFromReferenceAsync(long referencePayrollId, long newPayrollId, short year, short month)
        {
            var sql = @"
INSERT INTO dbo.PAY_PAYROLL
(
    ID,
    YEAR,
    MONTH,
    ORDER_NO,
    PAYROLL_TYPE_ID,
    EMPLOYEE_ID,
    CONTRACT_ID,
    ORGANIZATION_ID,
    DEPARTMENT_ID,
    OFFICE_ID,
    SECTION_ID,
    POSITION_ID,
    STAFF_STATUS,
    TITLE_ID,
    CURRENCY,
    BASE_CURRENCY,
    PAYMENT_CURRENCY,
    BRANCH_ID,
    START_DATE,
    END_DATE,
    GROSS_SALARAY,
    SALARY_CALCULATION_TYPE,
    TOTAL_GROSS_SALARY,
    TOTAL_COST,
    NET_SALARY,
    NET_PAYED,
    CALCULATION_DATE,
    PAYMENT_DATE,
    BANK_ACCOUNT_NO,
    ACCOUNT_NAME,
    ACCOUNT_SURNAME,
    EXCHANGE_RATE,
    PAYMENT_RATE,
    CONFIRMATION,
    ERROR_STATUS,
    SALARY_PAYROLL,
    DIFFERENCE_PAYROLL,
    DIFFERENCE_YEAR,
    DIFFERENCE_MONTH,
    DIFFERENCE_ORDER_NO,
    CHECK_NO,
    PAYED,
    SALARY_GROUP_ID,
    GRADE_ID,
    STEP_ID,
    PROFESSION_ID,
    AUTHORIZATION_ID,
    INSERT_DATE_TIME,
    UPDATE_DATE_TIME,
    STATUS,
    INSERT_USER_ID,
    UPDATE_USER_ID,
    ACCOUNT_MIDNAME,
    PAY_PERIOD,
    GROUP_ID,
    IS_SEND_EMAIL,
    IS_ON_PERMANENT_STAFF
)
SELECT
    @NewPayrollId,
    @Year,
    @Month,
    ORDER_NO,
    PAYROLL_TYPE_ID,
    EMPLOYEE_ID,
    CONTRACT_ID,
    ORGANIZATION_ID,
    DEPARTMENT_ID,
    OFFICE_ID,
    SECTION_ID,
    POSITION_ID,
    STAFF_STATUS,
    TITLE_ID,
    CURRENCY,
    BASE_CURRENCY,
    PAYMENT_CURRENCY,
    BRANCH_ID,
    START_DATE,
    END_DATE,
    GROSS_SALARAY,
    SALARY_CALCULATION_TYPE,
    TOTAL_GROSS_SALARY,
    TOTAL_COST,
    NET_SALARY,
    NET_PAYED,
    CALCULATION_DATE,
    PAYMENT_DATE,
    BANK_ACCOUNT_NO,
    ACCOUNT_NAME,
    ACCOUNT_SURNAME,
    EXCHANGE_RATE,
    PAYMENT_RATE,
    CONFIRMATION,
    ERROR_STATUS,
    SALARY_PAYROLL,
    DIFFERENCE_PAYROLL,
    DIFFERENCE_YEAR,
    DIFFERENCE_MONTH,
    DIFFERENCE_ORDER_NO,
    CHECK_NO,
    PAYED,
    SALARY_GROUP_ID,
    GRADE_ID,
    STEP_ID,
    PROFESSION_ID,
    AUTHORIZATION_ID,
    GETDATE(),
    GETDATE(),
    STATUS,
    INSERT_USER_ID,
    UPDATE_USER_ID,
    ACCOUNT_MIDNAME,
    PAY_PERIOD,
    GROUP_ID,
    IS_SEND_EMAIL,
    IS_ON_PERMANENT_STAFF
FROM dbo.PAY_PAYROLL
WHERE ID = @ReferencePayrollId";

            var parameters = new[]
            {
                new SqlParameter("@NewPayrollId", newPayrollId),
                new SqlParameter("@Year", year),
                new SqlParameter("@Month", month),
                new SqlParameter("@ReferencePayrollId", referencePayrollId)
            };

            int affectedRows = await _context.Database.ExecuteSqlRawAsync(sql, parameters);

            if (affectedRows == 0)
                throw new Exception("Referans payroll-dan yeni payroll yaradıla bilmədi.");
        }

        private async Task ClonePayrollDetailFromReferenceAsync(
            long referencePayrollId,
            long newPayrollId,
            int componentId,
            decimal salaryAmount)
        {
            var sql = @"
INSERT INTO dbo.PAY_PAYROLL_DETAILS
(
    PAYROLL_ID,
    COMPONENT_ID,
    EFFECT_TO_NET,
    WORKING_TYPE,
    CURRENCY_ID,
    EXCHANGE_RATE,
    ADD_TO_EARNINGS,
    EMPLOYEE_AMOUNT,
    EMPLOYER_AMOUNT,
    EMPLOYEE_FULL_AMOUNT,
    NET_AMOUNT,
    EMPOYEE_FULL_NET_AMOUNT,
    EMPLOYEE_RATE,
    EMPLOYER_RATE,
    REMAINING_BASE,
    BASE,
    INITIAL_BASE,
    INITIAL_REMAINING_BASE,
    CALCULATION_DAYS,
    UNIT,
    PERIOD,
    ORIGINE,
    ERROR_STATUS,
    AUTHORIZATION_TYPE_ID,
    EXPLANATION,
    FOR_WHICH_MONTH_PAYED,
    RESULT_CALCED_FORMULA,
    BASE_CALCED_FORMULA,
    SOURCE_ID,
    SOURCE_TYPE,
    STATUS,
    INSERT_USER_ID,
    INSERT_DATE_TIME,
    UPDATE_USER_ID,
    UPDATE_DATE_TIME,
    VACATION_ID,
    RELATED_MONTH,
    RELATED_YEAR
)
SELECT
    @NewPayrollId,
    COMPONENT_ID,
    EFFECT_TO_NET,
    WORKING_TYPE,
    CURRENCY_ID,
    EXCHANGE_RATE,
    ADD_TO_EARNINGS,
    @EmployeeAmount,
    EMPLOYER_AMOUNT,
    EMPLOYEE_FULL_AMOUNT,
    NET_AMOUNT,
    EMPOYEE_FULL_NET_AMOUNT,
    EMPLOYEE_RATE,
    EMPLOYER_RATE,
    REMAINING_BASE,
    BASE,
    INITIAL_BASE,
    INITIAL_REMAINING_BASE,
    CALCULATION_DAYS,
    UNIT,
    PERIOD,
    ORIGINE,
    ERROR_STATUS,
    AUTHORIZATION_TYPE_ID,
    EXPLANATION,
    FOR_WHICH_MONTH_PAYED,
    RESULT_CALCED_FORMULA,
    BASE_CALCED_FORMULA,
    SOURCE_ID,
    SOURCE_TYPE,
    STATUS,
    INSERT_USER_ID,
    GETDATE(),
    UPDATE_USER_ID,
    GETDATE(),
    VACATION_ID,
    RELATED_MONTH,
    RELATED_YEAR
FROM dbo.PAY_PAYROLL_DETAILS
WHERE PAYROLL_ID = @ReferencePayrollId
  AND COMPONENT_ID = @ComponentId";

            var parameters = new[]
            {
                new SqlParameter("@ReferencePayrollId", referencePayrollId),
                new SqlParameter("@NewPayrollId", newPayrollId),
                new SqlParameter("@ComponentId", componentId),
                new SqlParameter("@EmployeeAmount", salaryAmount)
            };

            int affectedRows = await _context.Database.ExecuteSqlRawAsync(sql, parameters);

            if (affectedRows == 0)
                throw new Exception(
                    $"Referans detail-dən yeni detail yaradıla bilmədi. ReferencePayrollId: {referencePayrollId}, NewPayrollId: {newPayrollId}, ComponentId: {componentId}");
        }

        private async Task UpdatePayrollDetailAmountAsync(long payrollId, int componentId, decimal salaryAmount)
        {
            var sql = @"
UPDATE dbo.PAY_PAYROLL_DETAILS
SET EMPLOYEE_AMOUNT = @EmployeeAmount,
    UPDATE_DATE_TIME = GETDATE()
WHERE PAYROLL_ID = @PayrollId
  AND COMPONENT_ID = @ComponentId";

            var parameters = new[]
            {
                new SqlParameter("@EmployeeAmount", salaryAmount),
                new SqlParameter("@PayrollId", payrollId),
                new SqlParameter("@ComponentId", componentId)
            };

            int affectedRows = await _context.Database.ExecuteSqlRawAsync(sql, parameters);

            if (affectedRows == 0)
                throw new Exception(
                    $"Update üçün payroll detail tapılmadı. PayrollId: {payrollId}, ComponentId: {componentId}");
        }
    
}
}










