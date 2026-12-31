using Microsoft.AspNetCore.Builder;
using BL;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // רישום BL, DAL ו-AutoMapper
        builder.Services.AddLibraryServices();

        // הרשאה לאתר ה-React לפנות לשרת
        builder.Services.AddCors(options =>
            options.AddDefaultPolicy(policy => policy
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()));

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // בפיתוח ה-React פונה ב-http, והפניה ל-https הייתה חוסמת את הקריאות
        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.UseCors();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}