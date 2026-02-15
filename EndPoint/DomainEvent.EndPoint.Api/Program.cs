
using DomainEvent.Core.ApplicationService;
using DomainEvent.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace DomainEvent.EndPoint.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<Context>(c => c.UseSqlServer("Server =.; Database=PersonDb;User Id = sa;Password=sa; MultipleActiveResultSets=true; Encrypt = false"));
            builder.Services.AddScoped<PersonService>();
            
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
