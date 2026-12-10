namespace TaskApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using TaskApi.Models;
    using TaskApi.Services;

    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly TaskAppDbContext _context;

        public TaskController(TaskAppDbContext context)
        {
            _context = context;
        }

        // GET: api/Task
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserTask>>> GetUserTasks() // Select * from task
        {
            return await _context.Usertasks.ToListAsync();
        }

        // GET: api/Task/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserTask>> GetUserTask(int id) // Select * task where id = '?'
        {
            var userTask = await _context.Usertasks.FindAsync(id);

            if (userTask == null)
            {
                return NotFound();
            }

            return userTask;
        }

        // POST: api/Task
        [HttpPost]
        public async Task<ActionResult<UserTask>> PostUserTask(UserTask userTask)
        {
            _context.Usertasks.Add(userTask);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserTask), new { id = userTask.Id }, userTask);
        }

        // PUT: api/Task/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUserTask(int id, UserTask userTask)   // Update <table> Set title = '?' Where id = '?' 
        {
            if (id != userTask.Id)
            {
                return BadRequest();
            }

            _context.Entry(userTask).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserTaskExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Task/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserTask(int id)
        {
            var userTask = await _context.Usertasks.FindAsync(id);
            if (userTask == null)
            {
                return NotFound();
            }

            _context.Usertasks.Remove(userTask);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserTaskExists(int id)
        {
            return _context.Usertasks.Any(e => e.Id == id);
        }
    }
}