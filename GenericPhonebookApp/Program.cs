using GenericPhonebookApp.Data;
using GenericPhonebookApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace GenericPhonebookApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        string dbPath = "database.db";

        // if (builder.Environment.IsDevelopment())
        // {
        //     dbPath = "database.db";
        // }
        // else
        // {
        //     string actualPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
        //     dbPath = Path.Join(actualPath, "database.db");
        // }
        //
        // Add services to the container.
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}")
        );

        // Register Repositories Section
        builder.Services.AddScoped<IPhonebookEntryRepository, PhonebookEntryRepository>();

        // Register Controllers
        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
