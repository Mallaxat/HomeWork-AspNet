using System.Linq.Expressions;
using HomeWork.Models;
var builder = WebApplication.CreateBuilder(args);
//регистрируем класс-конфигуратор в DI контейнер
builder.Services.Configure<ApplicationOptions>(builder.Configuration.GetSection("Application"));
//Валидация и проверки 
builder.Services.AddOptions<ApplicationOptions>().
    Validate(options => !string.IsNullOrWhiteSpace(options.Name),"Name не должен быть пустым")
    .Validate(options => !string.IsNullOrWhiteSpace(options.Version),"Version не должен быть пустым")
    .Validate(options => options.MaxItems > 0,"MaxItems должен быть больше нуля")
    .ValidateOnStart(); 

builder.Services.AddSingleton<ApplicationInfoService>();
var app = builder.Build();
//Task_1
app.MapGet("/Task_1", () =>
{
    return new
    {
        Name = app.Configuration["Application:Name"],
        Version = app.Configuration["Application:Version"],
        MaxItems = app.Configuration["Application:MaxItems"]
    };
});
app.MapGet("/Task_2", (ApplicationInfoService serv) =>
{
    ApplicationOptions programmSetting = new();
    app.Configuration.GetSection("Application").Bind(programmSetting);
    
    return serv.GetProgrammConfig();
});


app.Run();