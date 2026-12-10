using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
public class Student
{
    [Key]
    public int Id { get; set; }
    [StringLength(100)]
    public string Name { get; set; }
    [StringLength(255)]
    public string Email { get; set; }
    [Range(4, 20)]
    public int Age { get; set; }
    [StringLength(100)]
    public string Course { get; set; }
    [StringLength(100)]
    public string Department { get; set; }

}