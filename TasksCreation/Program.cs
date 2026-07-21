using FluentValidation;
using Microsoft.AspNetCore.OpenApi;
using TasksCreation.Application.Interfaces;
using TasksCreation.Application.Services;
using TasksCreation.Application.Validator;
using TasksCreation.Infrastructure.Repositories;
using TasksCreation.Presentation.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<SubTaskService>();
builder.Services.AddSingleton<ITaskRepository, TaskRepository>();

builder.Services.AddControllers((options =>
{
    options.Filters.Add<ValidationFilter>();
}));

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowReact");

app.MapControllers();

app.Run();