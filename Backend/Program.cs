using Backend.Model;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

string connectionString = builder.Configuration.GetConnectionString("default") ?? throw new ArgumentNullException("connectionstring is null");
builder.Services.AddDbContext<AppDbContext>(op => op.UseSqlite(connectionString) );


var app = builder.Build();

app.MapControllers();

app.Run();
