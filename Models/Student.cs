using System.ComponentModel.DataAnnotations;

namespace TestOData.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        public DateTime EnrollmentDate { get; set; }
        
        // Navigation property
        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
