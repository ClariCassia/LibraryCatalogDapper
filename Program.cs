using LibraryCatalogDapper.Data;
using LibraryCatalogDapper.Endpoints;
using LibraryCatalogDapper.Extensions;
using LibraryCatalogDapper.Repositories;

var builder = WebApplication.CreateBuilder(args);
var corsPolicyName = "AllowApp";

builder.Services.AddCustomCors(corsPolicyName);
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors(corsPolicyName);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";
DatabaseSetup.ConfigureDatabase(connectionString);

app.MapBookEndpoints();

app.Run();