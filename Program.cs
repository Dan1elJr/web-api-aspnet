using MeuTodo.Data;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Adicionando o Controller e configurando a injeção de dependência
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MeuTodo API", Version = "v1" });
});
//mapeando o contexto do banco de dados para a injeção de dependência
builder.Services.AddDbContext<AppDbContext>();

// Buildando a aplicação
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("v1/swagger.json", "MeuTodo API v1");
    });
}

//Mapeando os controllers para a aplicação
app.MapControllers();

//Configurando a rota padrão para a aplicação
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );     

app.Run();
