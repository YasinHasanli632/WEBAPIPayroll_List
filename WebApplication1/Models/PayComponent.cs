using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("PAY_COMPONENT", Schema = "dbo")]
    public class PayComponent
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("SHORT_NAME")]
        public string? ShortName { get; set; }
    }
}
