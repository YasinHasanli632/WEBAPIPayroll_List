using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("PAY_PAYROLL_DETAILS", Schema = "dbo")]
    public class PayPayrollDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public long Id { get; set; }

        [Column("PAYROLL_ID")]
        public long? PayrollId { get; set; }

        [Column("COMPONENT_ID")]
        public int? ComponentId { get; set; }

        [Column("EMPLOYEE_AMOUNT")]
        public decimal? EmployeeAmount { get; set; }

        [Column("STATUS")]
        public short? Status { get; set; }
    }
}
