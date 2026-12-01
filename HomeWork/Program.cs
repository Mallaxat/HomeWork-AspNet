using HomeWork.Db;
using HomeWork.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var mysqlConnectionString = builder.Configuration.GetConnectionString("MySQL");
    options.UseMySQL(mysqlConnectionString);
});
builder.Services.AddScoped<IBookRepository,EfBookRepository>();

var app = builder.Build();


// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();
