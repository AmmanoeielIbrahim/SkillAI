using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SkillAI.Persistence.Data;

namespace SkillAI.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region services

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddDbContext<ApplicationDbContext>(e =>
                e.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            #endregion services

            var app = builder.Build();

            #region Pipelines

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();

            #endregion Pipelines
        }
    }
}