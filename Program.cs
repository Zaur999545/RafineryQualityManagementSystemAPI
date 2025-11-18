using Microsoft.EntityFrameworkCore;
using RafineryQualityManamentSystemAPI.Data;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using RafineryQualityManamentSystemAPI.Middleware;
using AutoMapper;
using RafineryQualityManamentSystemAPI.Profiles;

var builder = WebApplication.CreateBuilder(args);

// --- CORS-u əlavə et ---
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()    // Hər hansı domain-dən gələn sorğunu qəbul edir
              .AllowAnyHeader()    // Hər hansı header-i qəbul edir
              .AllowAnyMethod();   // GET, POST, PUT, DELETE hamısı icazə veriləcək
    });
});

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value!.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors)
                .Select(x => x.ErrorMessage)
                .ToArray();

            var responseObj = new
            {
                Message = "Validation failed",
                Errors = errors
            };

            return new BadRequestObjectResult(responseObj);
        };
    });

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<RafineryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// --- 🔹 DATABASE INITIALIZATION (mütləq app.Run()-dan əvvəl olmalıdır) ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RafineryContext>();
    db.Database.Migrate(); // Bütün migration-ları tətbiq edir

    // 🔹 Seed data əlavə edildi
    DbInitializer.Initialize(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
