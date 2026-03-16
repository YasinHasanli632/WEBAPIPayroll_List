namespace WebApplication1.Models
{
    // PayrollType məlumatlarını tutan model
    public class PayrollType
    {
        public int Id { get; set; }               // PayrollType-un unikal identifikatoru
        public string Name { get; set; } = string.Empty; // PayrollType-un adı, boş olmaması üçün default ""
        public int Status { get; set; }           // Status, aktiv/passiv və ya başqa vəziyyətləri göstərmək üçün
    }
}