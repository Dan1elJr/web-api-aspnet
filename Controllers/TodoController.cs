using System;
using MeuTodo.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeuTodo.Controllers;

[ApiController]
[Route("v1")]
public class TodoController:ControllerBase
{
    [HttpGet("todos")]
    public List<Todo> Get()
    {
        return new List<Todo>();
    }
}
