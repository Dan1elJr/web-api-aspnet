using System;
using System.Drawing;
using MeuTodo.Data;
using MeuTodo.Models;
using MeuTodo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MeuTodo.Controllers;

[ApiController]
[Route("v1")]
public class TodoController : ControllerBase
{
    // DbContext injetado via construtor, permitindo o acesso ao banco de dados
    private readonly AppDbContext _context;

    // O DbContext é injetado aqui
    public TodoController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("todos")]
    [ProducesResponseType(typeof(List<Todo>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsync()
    {
        var todos = await _context
            .Todos
            .AsNoTracking()
            .ToListAsync();

        return Ok(todos);
    }

    [HttpGet("todos/{id}")]
    [ProducesResponseType(typeof(Todo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
    {
        var todo = await _context
            .Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return todo == null 
        ? NotFound() 
        : Ok(todo);
    }

    [HttpPost("todos")]
    [ProducesResponseType(typeof(Todo), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostAsync(
        [FromBody] 
        CreateTodoViewModel model)
    {
        if(!ModelState.IsValid)
            return BadRequest();

        var todo = new Todo
        {
            CreatedAt= DateTime.Now,
            Done = false,
            Title = model.Title
        };

        try
        {
            await _context.Todos.AddAsync(todo);
            await _context.SaveChangesAsync();

            return Created($"v1/todos/{todo.Id}", todo);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }

    [HttpPut("todos/{id}")]
    [ProducesResponseType(typeof(Todo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutAsync(
        [FromBody] 
        CreateTodoViewModel model,
        [FromRoute] 
        int id)
    {
        if(!ModelState.IsValid)
            return BadRequest();

        var todo = await _context.Todos.FirstOrDefaultAsync(
            x => x.Id == id
            );

        if(todo == null)
            return NotFound();      

        try
        {
            todo.Title = model.Title;

            _context.Todos.Update(todo);
            await _context.SaveChangesAsync();

            return Ok(todo);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }

    [HttpDelete("todos/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] int id)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(
            x => x.Id == id
            );
        try{
            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception)
        {
            return BadRequest();
        }    
    }
}
