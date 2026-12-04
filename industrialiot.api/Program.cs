using IndustrialIoT.API.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var dbPath = Path.Combine(
    builder.Environment.ContentRootPath,
    "industrial_iot.db");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddSingleton<MachineMonitor>(serviceProvider =>
{
    var monitor = new MachineMonitor();
    monitor.GenerateMachines(4);
    return monitor;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/api/machines", async (AppDbContext db) =>
{
    var machines = await db.Machines
        .AsNoTracking()
        .Select(machine => new
        {
            machine.MachineId,
            machine.MachineName,
            machine.Status
        })
        .ToListAsync();

    return Results.Ok(machines);
});

app.MapGet("/api/machines/{id}", async (int id, int? limit, AppDbContext db) =>
{
    
    if (limit.HasValue && (limit.Value < 1 || limit.Value > 100))
{
    return Results.BadRequest(new
    {
        Message = "Limit must be between 1 and 100."
    });
}

int readingLimit = limit ?? 10;

    var machine = await db.Machines
        .AsNoTracking()
        .Where(m => m.MachineId == id)
        .Select(m => new
        {
            m.MachineId,
            m.MachineName,
            m.Status,

            SensorReadings = m.SensorReadings
                .OrderByDescending(r => r.ReadingTime)
                .ThenByDescending(r => r.ReadingId)
                .Take(readingLimit)
                .Select(r => new
                {
                    r.ReadingId,
                    r.Temperature,
                    r.Humidity,
                    r.Pressure,
                    r.Status,
                    r.ReadingTime
                })
                .ToList()
        })
        .FirstOrDefaultAsync();

    if (machine == null)
    {
        return Results.NotFound(new
        {
            Message = $"Machine with ID {id} was not found."
        });
    }

    return Results.Ok(machine);
});

app.MapGet("/api/machines/{id}/status", async (int id, AppDbContext db) =>
{
    var machine = await db.Machines
        .AsNoTracking()
        .Where(m => m.MachineId == id)
        .Select(m => new
        {
            m.MachineId,
            m.Status
        })
        .FirstOrDefaultAsync();

    if (machine == null)
    {
        return Results.NotFound(new
        {
            Message = $"Machine with ID {id} was not found."
        });
    }

    return Results.Ok(machine);
});

app.MapGet("/api/machines/{id}/readings",
    async (int id, int? limit, AppDbContext db) =>
{
    // Validate limit
    if (limit.HasValue && (limit.Value < 1 || limit.Value > 100))
    {
        return Results.BadRequest(new
        {
            Message = "Limit must be between 1 and 100."
        });
    }

    int readingLimit = limit ?? 10;

    // Check whether machine exists
    bool machineExists = await db.Machines
        .AnyAsync(m => m.MachineId == id);

    if (!machineExists)
    {
        return Results.NotFound(new
        {
            Message = $"Machine with ID {id} was not found."
        });
    }

    // Retrieve sensor history
    var readings = await db.SensorReadings
        .AsNoTracking()
        .Where(r => r.MachineId == id)
        .OrderByDescending(r => r.ReadingTime)
        .ThenByDescending(r => r.ReadingId)
        .Take(readingLimit)
        .Select(r => new
        {
            r.ReadingId,
            r.MachineId,
            r.Temperature,
            r.Humidity,
            r.Pressure,
            r.Status,
            r.ReadingTime
        })
        .ToListAsync();

    return Results.Ok(readings);
});

app.MapPost("/api/machines/{id}/refresh",
    async (int id, AppDbContext db, MachineMonitor monitor) =>
{
    // 1. Find machine in database
    var dbMachine = await db.Machines
        .FirstOrDefaultAsync(m => m.MachineId == id);

    if (dbMachine == null)
    {
        return Results.NotFound(new
        {
            Message = $"Machine with ID {id} was not found."
        });
    }

    // 2. Find matching simulator machine
    var simulatorMachine = monitor.Machines
        .FirstOrDefault(m => m.MachineID == dbMachine.MachineName);

    if (simulatorMachine == null)
    {
        return Results.NotFound(new
        {
            Message = $"Simulator for {dbMachine.MachineName} was not found."
        });
    }

    // 3. Generate new readings
    List<string> errors = simulatorMachine.RefreshReadings();

    // 4. Update machine status
    dbMachine.Status = simulatorMachine.Status.ToString();

    // 5. Create sensor reading record
    var reading = new IndustrialIoT.API.Models.SensorReading
    {
        MachineId = dbMachine.MachineId,
        Temperature = simulatorMachine.Temperature,
        Humidity = simulatorMachine.Humidity,
        Pressure = simulatorMachine.Pressure,
        Status = simulatorMachine.Status.ToString(),
        ReadingTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
    };

    db.SensorReadings.Add(reading);

    // 6. Save changes
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        dbMachine.MachineId,
        dbMachine.MachineName,
        dbMachine.Status,
        Temperature = reading.Temperature,
        Humidity = reading.Humidity,
        Pressure = reading.Pressure,
        reading.ReadingTime,
        Errors = errors
    });
});

app.Run();
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
