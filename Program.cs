
using Microsoft.EntityFrameworkCore;
using SplitWise.Extensions;
using SplitWise.Models.Entities;

namespace SplitWise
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


            builder.Services.AddSplitWiseServices();

            builder.Services.AddDbContext<SplitWiseContext>(
                options =>
                options.UseSqlServer(builder
                .Configuration
                .GetConnectionString("SplitWiseDatabase")));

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
