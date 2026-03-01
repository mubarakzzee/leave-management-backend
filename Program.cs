using Leave_Management.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Leave_Management
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // SQL Server
            builder.Services.AddDbContext<LmpDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

            // Caching
            builder.Services.AddResponseCaching();
            builder.Services.AddMemoryCache();

            //builder.Services.AddControllers();
            // Controllers + minimal JSON
            builder.Services.AddControllers().AddJsonOptions(o =>
            {
                o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                o.JsonSerializerOptions.PropertyNameCaseInsensitive = true; // important
                o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            // CORS for Vite dev
            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy("dev", p => p
                    .WithOrigins("http://localhost:4200", "https://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseCors("dev");
            app.UseResponseCaching();

            app.MapControllers();

            // Ensure DB & seed
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<LmpDbContext>();
                db.Database.Migrate();
            }

            app.Run();
        }
    }
}
