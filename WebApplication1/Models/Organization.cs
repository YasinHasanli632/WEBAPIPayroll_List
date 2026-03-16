namespace WebApplication1.Models
{
    // Organization məlumatlarını tutan model
    public class Organization
    {
        public int Id { get; set; }               // Organization-un unikal identifikatoru
        public string Name { get; set; } = string.Empty; // Organization-un adı, boş olmaması üçün default ""
        public int OurOrganization { get; set; }  // Layihəyə xas əlavə property, məsələn "bizim organization" flag-i
        public int Status { get; set; }           // Status, aktiv/passiv və ya başqa vəziyyətləri göstərmək üçün
    }
}