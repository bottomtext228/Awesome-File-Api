using System.Text.Json.Serialization;
using backend;
using backend.Background;
using backend.Helpers;
using backend.Interfaces;
using backend.Middlewares;
using backend.Options;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

// Use Serilog as the logging provider
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

Log.Information("Starting AwesomeFile API.");

try // wrap program startup
{

    builder.Host.UseSerilog();

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Awesome Files API",
            Version = "v1",
            Description = "API for managing file archives"
        });

        var xmlFile = "backend.xml"; // Adjust path if needed
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        options.IncludeXmlComments(xmlPath);
    });


    builder.Services.AddDbContext<ApplicationDbContext>(opt =>
        opt.UseInMemoryDatabase("db"));

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()); // for enums serialization
        });

    // files and archive directories configuration
    builder.Services.AddOptions<FilesOptions>()
        .Bind(builder.Configuration.GetSection("Files"))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    var filesDir = builder.Configuration["Files:FilesDirectory"]!;
    var archivesDir = builder.Configuration["Files:ArchiveDirectory"]!;

    // ensure directories exist
    if (!Directory.Exists(filesDir))
    {
        Directory.CreateDirectory(filesDir);
        Log.Information($"Created files directory at {filesDir}");
    }

    if (!Directory.Exists(archivesDir))
    {
        Directory.CreateDirectory(archivesDir);
        Log.Information($"Created archives directory at {archivesDir}");
    }


    // Services
    builder.Services.AddSingleton<IFileHelper, FileHelper>();
    builder.Services.AddSingleton<IArchiveTaskQueue, ArchiveTaskQueue>();
    builder.Services.AddSingleton<IArchiveTaskRegistry, ArchiveTaskRegistry>();
    builder.Services.AddHostedService<ArchiveWorker>();
    builder.Services.AddScoped<IArchiveService, ArchiveService>();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails(); // needed for exception handler

    var app = builder.Build();

    // Configure the HTTP request pipeline.

    // swagger docs
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // log user requests
    app.UseSerilogRequestLogging();

    // catch global exceptions
    app.UseExceptionHandler();

    app.MapControllers();

    await app.RunAsync();

    Log.Information("AwesomeFile API stopped.");
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "An unhandled exception occured during API starting.");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}
