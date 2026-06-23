using LibraryCatalogDapper.Data;
using LibraryCatalogDapper.Endpoints;
using LibraryCatalogDapper.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IBookRepository, BookRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";

DatabaseSetup.ConfigureDatabase(connectionString);

app.MapBookEndpoints();

app.Run();