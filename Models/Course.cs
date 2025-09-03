using System.ComponentModel.DataAnnotations;

namespace TestOData.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        public int Credits { get; set; }
        
        [StringLength(20)]
        public string CourseCode { get; set; } = string.Empty;
        
        // Navigation property
        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
