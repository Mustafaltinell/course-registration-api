using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace VTWeb1.Models
{
    public class Student
    {
        [Key]
      
        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int? AdvisorID { get; set; }

        // Advisor ile ilişkili Navigation Property
        [ForeignKey(nameof(AdvisorID))]
        public virtual Advisors? Advisors { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set; }

        // Navigation Properties
        public virtual ICollection<StudentCourseSelections> StudentCourseSelections { get; set; } = new List<StudentCourseSelections>();
        public virtual ICollection<NonConfirmedSelections> NonConfirmedSelections { get; set; }

    }
}