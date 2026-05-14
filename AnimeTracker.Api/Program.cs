using Microsoft.EntityFrameworkCore;
using AnimeTracker.Api.Data;
using AnimeTracker.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.Configure<AnimeSearchSettings>(builder.Configuration.GetSection("AnimeSearchSettings"));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<TrackerContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers();

builder.Services.AddScoped<AnimeSearchService>();
builder.Services.AddScoped<MediaEntryService>();

// We need Swashbuckle for the actual Swagger UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Ignore the HTTPS redirect warning for now by just commenting it out for local dev over HTTP
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
