// Program.cs
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors(); // lägg till denna rad innan dina endpoints



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/highscores", async (AppDbContext db, int limit = 10) =>
{
    var scores = await db.HighScores
        .OrderByDescending(h => h.Score)
        .Take(limit)
        .ToListAsync();
    return Results.Ok(scores);
});

app.MapPost("/highscores", async (AppDbContext db, HighScore newScore) =>
{
    newScore.CreatedAt = DateTime.UtcNow;
    db.HighScores.Add(newScore);
    await db.SaveChangesAsync();

    int rank = await db.HighScores
        .CountAsync(h => h.Score > newScore.Score) + 1;

    return Results.Ok(new { highScore = newScore, rank });
});

app.MapGet("/highscores/rank", async (AppDbContext db, string playerName) =>
{
    var entry = await db.HighScores
        .Where(h => h.PlayerName == playerName)
        .OrderByDescending(h => h.Score)
        .FirstOrDefaultAsync();

    if (entry == null)
        return Results.NotFound();

    int rank = await db.HighScores
        .CountAsync(h => h.Score > entry.Score) + 1;

    return Results.Ok(new { rank, score = entry.Score, waveReached = entry.WaveReached });
});



var port = Environment.GetEnvironmentVariable("PORT") ?? "5099";
app.Run($"http://0.0.0.0:{port}");
app.Run();