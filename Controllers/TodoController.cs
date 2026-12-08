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
    public async Task<IActionResult> Get()
    {
        var todos = await _context
            .Todos
            .AsNoTracking()
            .ToListAsync();

        return Ok(todos);
    }
}
