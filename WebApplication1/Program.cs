
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.MiddleWares;
using WebApplication1.Repositories;
using WebApplication1.Services;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddDbContext<StudentDBContext>(options => {
                options.UseSqlServer(builder.Configuration.GetConnectionString("StudentDB"));
            });
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<IStudentRepo,StudentRepo>();
            builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();

            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<IDepartmentService, DepartmentService>();

            builder.Services.AddCors(options => {

                options.AddPolicy("Allow All", policy =>
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().WithMethods("GET");

                });

                options.AddPolicy("RestrictEdit", policy => {

                    var origins = builder.Configuration.GetSection("Origins:RestrictEdit").Get<List<string>>();
                    policy.AllowAnyHeader().WithMethods("POST","PUT","DELETE")
                                           .WithOrigins(origins.ToArray());
                
                });
            
            
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<GlobalExceptionHandlerMiddleWare>();
            app.UseMiddleware<LoggingMiddleWare>();

            app.UseHttpsRedirection();

            app.UseCors("Allow All");

            app.UseAuthorization();

            app.MapControllers();

            app.MapGet("minimalAPI", () => "this is a minimal API");

            app.Run();
        }
    }
}
