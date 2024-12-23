using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VTWeb1.Models
{
    
    public class CourseQuota
    {
        [Key]
        public int CourseID { get; set; }


        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Kontenjan en az 1 olmalıdır.")]

        public int Quota { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Kalan kontenjan sıfır veya daha büyük olmalıdır.")]
        public int RemainingQuota { get; set; }
        public virtual Course Course { get; set; }


    }
}