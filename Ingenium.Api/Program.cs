using Microsoft.EntityFrameworkCore;
using Ingenium.Infrastructure.Data;
using Ingenium.Infrastructure.Repositories;
using Ingenium.Core.Interfaces;
using Ingenium.Api.Helpers;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// 1. Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Configure the Physical DataSource
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.EnableDynamicJson(); 
dataSourceBuilder.UseVector(); 
var dataSource = dataSourceBuilder.Build();

// 3. Register DbContext (The Architect needs the Vector plugin too!)
builder.Services.AddDbContext<IngeniumDbContext>(options =>
    options.UseNpgsql(dataSource, o => o.UseVector()));

// 4. Repositories
builder.Services.AddScoped<INodeRepository, NodeRepository>();

// 5. Controllers + JSON Converter
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new VectorJsonConverter());
    });

// 6. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/", () => "Ingenium Engine: Operational");

app.Run();