using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestOData.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public int CourseId { get; set; }
        
        [Required]
        [Range(0.0, 4.0)]
        public decimal GradeValue { get; set; }
        
        [StringLength(2)]
        public string LetterGrade { get; set; } = string.Empty;
        
        public DateTime DateAssigned { get; set; }
        
        // Navigation properties
        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; } = null!;
        
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; } = null!;
    }
}
