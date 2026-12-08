using System;
using MeuTodo.Data;
using MeuTodo.Models;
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
    public async Task<IActionResult> GetAsync()
    {
        var todos = await _context
            .Todos
            .AsNoTracking()
            .ToListAsync();

        return Ok(todos);
    }

    [HttpGet("todos/{id}")]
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
}
