using System.ComponentModel.DataAnnotations;
using System.Xml;


namespace VTWeb1.Models
{
public class Advisors 
{
    [Key] 
    public int AdvisorID { get; set; } 

    public string FullName { get; set; } 

    public string Title { get; set; } 

    public string Department { get; set; } 

    public string Email { get; set; } 

    // Navigasyon Özelliði  Bu danýþmanýn atanmýþ öðrencilerini temsil eder
    public ICollection<Student>? Students { get; set; } 
}
}

