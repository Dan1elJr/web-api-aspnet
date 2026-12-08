using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeuTodo.Models;

[Table("Tarefas")]
public class Todo
{

    [Key]
    [Column("Id")]
    public int Id { get; set; }
    [Column("Title")]
    public string? Title { get; set; }
    [Column("Done")]
    public bool Done { get; set; }

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
