using System;
using MeuTodo.Models;
using Microsoft.EntityFrameworkCore;

namespace MeuTodo.Data;

public class AppDbContext: DbContext
{
    //Configurando que a classe Todo será uma tabela no banco de dados
    public DbSet<Todo> Todos {get; set;}

    // Configurando a conexão com o banco de dados SQLite
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //Configura a conexão com o banco de dados SQLite, especificando o caminho do arquivo do banco de dados e habilitando o cache compartilhado
        optionsBuilder.UseSqlite("DataSource=app.db;cache=Shared");
    }
}
