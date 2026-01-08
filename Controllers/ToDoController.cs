using ASPCoreAPICRUD.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreAPICRUD
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private AppDbContext _dbContext;
        public ToDoController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTodo()
        {
            List<TodoModel> todoitems = _dbContext.TodoItems.ToList();
            return Ok(todoitems);
        }
        [HttpPost("CreateToDo")]
        public async Task<IActionResult> AddTodo([FromBody] ToDoRequest request)
        {
            TodoModel todoModel = new TodoModel(request);
            _dbContext.TodoItems.Add(todoModel);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTodoById), new { id = todoModel.Id }, todoModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodoById(int id)
        {
            var item = await _dbContext.TodoItems.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteToDo(int id)
        {
            TodoModel? item = await _dbContext.TodoItems.FindAsync(id);
            if (item != null)
            {
                _dbContext.Remove(item);
                await _dbContext.SaveChangesAsync();
                return Ok($"Item with {id} deleted");
            }
            return NotFound($"Item with {id} not found");

        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateToDo(int id, [FromBody] ToDoRequest request)
        {

            TodoModel? item = await _dbContext.TodoItems.FindAsync(id);
            if(item != null)
            {
                item.UpdateItemWithRequest(request);
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                return Ok(item);
            }
            return NotFound($"Item with {id} not found");
        }


    }
}
