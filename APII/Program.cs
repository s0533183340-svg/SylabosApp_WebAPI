using Microsoft.AspNetCore.Builder;
using BL;
using DAL;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddScoped<ILibraryBookDAL, LibraryBookDAL>();
        builder.Services.AddScoped<ILibrarySubjectDAL, LibrarySubjectDAL>();
        builder.Services.AddScoped<ILibraryBookBL, LibraryBookBL>();
        builder.Services.AddScoped<ILibrarySubjectBL, LibrarySubjectBL>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}