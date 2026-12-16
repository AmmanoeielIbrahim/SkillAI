using Scalar.AspNetCore;

namespace SkillAI.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Test For Pero
            // Test For Pero
            // Test For Pero
            #region services

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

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
