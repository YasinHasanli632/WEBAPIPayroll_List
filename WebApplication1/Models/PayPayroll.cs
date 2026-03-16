using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("PAY_PAYROLL", Schema = "dbo")]
    public class PayPayroll
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Column("EMPLOYEE_ID")]
        public long? EmployeeId { get; set; }

        [Column("YEAR")]
        public short? Year { get; set; }

        [Column("MONTH")]
        public short? Month { get; set; }

        [Column("PAYROLL_TYPE_ID")]
        public int? PayrollTypeId { get; set; }

        [Column("ORDER_NO")]
        public short? OrderNo { get; set; }

        [Column("STATUS")]
        public short? Status { get; set; }
    }
}

