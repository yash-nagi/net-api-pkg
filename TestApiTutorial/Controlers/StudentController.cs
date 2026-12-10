using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    public readonly AppDbContext _context;
    public StudentController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public async Task<List<Student>> GetStudents()
    {
        return await _context.Students.ToListAsync();
    }
    [HttpGet("{id}")]
    public async Task<Student> GetStudentById(int id)
    {
        return await _context.Students.FindAsync(id);
    }
    [HttpPost]
    public async Task<Student> CreateStudent(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }
    [HttpPut("{id}")]
    public async Task<Student> UpdateStudent(int id, Student student)
    {
        var existingStudent = await _context.Students.FindAsync(id);
        if (existingStudent == null)
        {
            return null;
        }
        existingStudent.Name = student.Name;
        existingStudent.Email = student.Email;
        existingStudent.Age = student.Age;
        existingStudent.Course = student.Course;
        existingStudent.Department = student.Department;

        await _context.SaveChangesAsync();
        return existingStudent;
    }
    [HttpDelete("{id}")]
    public async Task<bool> DeleteStudent(int id)
    {
        var existingStudent = await _context.Students.FindAsync(id);
        if (existingStudent == null)
        {
            return false;
        }
        _context.Students.Remove(existingStudent);
        await _context.SaveChangesAsync();
        return true;
    }
    [HttpPatch("{id}")]
    public async Task<Student> PatchStudent(int id, Student student)
    {
        var existingStudent = await _context.Students.FindAsync(id);
        if (existingStudent == null)
        {
            return null;
        }
        if (!string.IsNullOrEmpty(student.Name))
        {
            existingStudent.Name = student.Name;
        }
        if (!string.IsNullOrEmpty(student.Email))
        {
            existingStudent.Email = student.Email;
        }
        if (student.Age != 0)
        {
            existingStudent.Age = student.Age;
        }
        if (!string.IsNullOrEmpty(student.Course))
        {
            existingStudent.Course = student.Course;
        }
        if (!string.IsNullOrEmpty(student.Department))
        {
            existingStudent.Department = student.Department;
        }

        await _context.SaveChangesAsync();
        return existingStudent;
    }
}