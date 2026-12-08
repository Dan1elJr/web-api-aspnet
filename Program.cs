using MeuTodo.Data;

var builder = WebApplication.CreateBuilder(args);

// Adicionando o Controller e configurando a injeção de dependência
builder.Services.AddControllers();
//mapeando o contexto do banco de dados para a injeção de dependência
builder.Services.AddDbContext<AppDbContext>();

// Buildando a aplicação
var app = builder.Build();

//Mapeando os controllers para a aplicação
app.MapControllers();

//Configurando a rota padrão para a aplicação
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );     

app.Run();
