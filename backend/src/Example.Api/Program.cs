using Example.Application;
using Example.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);


builder.Services.AddControllers()
.AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.MaxDepth = 32;
    });
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{

    options.AddPolicy("AllowExampleWeb", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseCors("AllowExampleWeb");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();