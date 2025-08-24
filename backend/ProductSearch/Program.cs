using Microsoft.EntityFrameworkCore;
using ProductSearch.Data;

var builder = WebApplication.CreateBuilder(args);

// Bind config
var allowAllCors = "_allowAll";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: allowAllCors, policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// DbContext (SQLite by default)
var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=products.db";
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(allowAllCors);
app.MapControllers();

// Run on http://localhost:5000 for consistency with README
app.Urls.Add("http://localhost:5000");

app.Run();
