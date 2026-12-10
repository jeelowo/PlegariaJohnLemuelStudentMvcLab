using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Department
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Department Name")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
