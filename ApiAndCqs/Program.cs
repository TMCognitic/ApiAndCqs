using ApiAndCqs.Domain.Repositories;
using ApiAndCqs.Domain.Services;
using Microsoft.Data.SqlClient;
using Scalar.AspNetCore;
using System.Data.Common;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddTransient<DbConnection>(sp => new SqlConnection(configuration.GetConnectionString("Database")));
builder.Services.AddScoped<ICategorieRepository, CategorieService>();
//builder.Services.AddScoped<IFilmRepository, FilmService>();
//builder.Services.AddScoped<IActeurRepository, ActeurService>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
