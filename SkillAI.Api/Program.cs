using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Resend;
using Scalar.AspNetCore;
using SkillAI.Core.Abstractions;
using SkillAI.Core.Models;
using SkillAI.Persistence.Data;
using SkillAI.Persistence.Implementation;
using SkillAI.Services.Implementation;
using SkillAI.Services.Mappers;
using SkillAI.ServicesAbstraction.Abstractions;
using SkillAI.Shared.Setting;
using SkillAI.Shared.Validators.User;
using System.Text;

namespace SkillAI.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region services

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddMemoryCache();
            builder.Services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
            });
            builder.Services.AddDbContext<ApplicationDbContext>(e =>
                e.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
            {
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireDigit = true;
                options.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
            builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));
            builder.Services.Configure<ResendMailing>(builder.Configuration.GetSection("Resend"));
            builder.Services.Configure<Admin>(builder.Configuration.GetSection("Admin"));
            builder.Services.Configure<AiDeveloperSettings>(builder.Configuration.GetSection("AiDeveloper"));
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration.GetRequiredSection("JWT")["Issuer"],
                    ValidAudience = builder.Configuration.GetRequiredSection("JWT")["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetRequiredSection("JWT")["SecretKey"]!)),
                    ClockSkew = TimeSpan.Zero
                };
            });
            var apiKey = builder.Configuration["Resend:ApiKey"];
            builder.Services.AddResend(options => { options.ApiToken = apiKey!; });
            builder.Services.AddScoped<IEmailService, ResendEmailService>();
            builder.Services.AddScoped<DataSeeding>();
            builder.Services.AddScoped<IFileServices, FileServices>();
            builder.Services.AddScoped<IUserServices, UserServices>();
            builder.Services.AddScoped<IStudentServices, StudentServices>();
            builder.Services.AddScoped<ITrackService, TrackService>();
            builder.Services.AddScoped<IResourceService, ResourceService>();
            builder.Services.AddScoped<ICareerService, CareerService>();
            builder.Services.AddScoped<ISkillService, SkillService>();
            builder.Services.AddScoped<IMySkillService, MySkillService>();
            builder.Services.AddScoped<IOtpService, OtpService>();
            builder.Services.AddScoped<IFavoriteTrackService, FavoriteTrackService>();
            builder.Services.AddScoped<ICareerAssessmentService, CareerAssessmentService>();
            builder.Services.AddScoped<IQuestionFavoriteTrackService, QuestionFavoriteTrackService>();
            builder.Services.AddScoped<IQuestionCareerAssessmentService, QuestionCareerAssessmentService>();
            builder.Services.AddScoped<IRoadmapTaskService, RoadmapTaskService>();
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddScoped<IPointSettingService, PointSettingService>();
            builder.Services.AddHttpClient<IAiDeveloperService, AiDeveloperService>((sp, client) =>
            {
                var settings = builder.Configuration.GetSection("AiDeveloper").Get<AiDeveloperSettings>() ?? new();
                if (!string.IsNullOrWhiteSpace(settings.BaseUrl))
                    client.BaseAddress = new Uri(settings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(settings.TimeoutInSeconds > 0 ? settings.TimeoutInSeconds : 60);
            });
            builder.Services.AddScoped<UserMappers>();
            builder.Services.AddScoped<ProfileMappers>();
            builder.Services.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IFavoriteTrackRepo, FavoriteTrackRepo>();
            builder.Services.AddScoped<ICareerAssessmentRepo, CareerAssessmentRepo>();
            builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

            #endregion services

            var app = builder.Build();

            #region Create Scope

            using (var scope = app.Services.CreateScope())
            {
                var objectOfDataSeeding = scope.ServiceProvider.GetRequiredService<DataSeeding>();
                await objectOfDataSeeding.Seeding(app.Environment.IsDevelopment());
            }

            #endregion Create Scope

            #region Pipelines

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            app.UseResponseCompression();
            app.UseStaticFiles();
            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();

            #endregion Pipelines
        }
    }
}