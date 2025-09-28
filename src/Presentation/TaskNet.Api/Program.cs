using TaskNet.Application.Common.Extensions;
using TaskNet.Infrastructure.Persistence.Extensions;

namespace TaskNet.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddApplication();                                          // MediatR + Validators + AutoMapper + Behaviors
        builder.Services.AddPersistence(builder.Configuration, "AppConnection");    // AppDbContext + Repos + UoW + IClock

        builder.Services.AddControllers()
            .AddJsonOptions(o =>
            {
                o.JsonSerializerOptions.PropertyNamingPolicy = null;
                o.JsonSerializerOptions.WriteIndented = false;
            });
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddOpenApi();

        // CORS
        builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
            .AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseCors();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
