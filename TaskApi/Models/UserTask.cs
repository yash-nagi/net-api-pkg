using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
namespace TaskApi.Models
{
    public class UserTask
    {
        [Key]
        public int Id { get; set; }
        [StringLength(100)]
        public string? Title { get; set; }
        [StringLength(100)]
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}