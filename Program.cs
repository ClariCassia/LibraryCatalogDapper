using LibraryCatalogDapper.Data;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";

DatabaseSetup.ConfigureDatabase(connectionString);

app.Run();