
using AutoMapper;
using ExaminationSystem.Mapper;
using ExaminationSystem.Repositories;
using ExaminationSystem.Service;
using Microsoft.Extensions.DependencyInjection;
//using AutoMapper.Extensions.Microsoft.DependencyInjection;

namespace ExaminationSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            //builder.Services.AddAutoMapper(typeof(UserProfile).Assembly); 
            builder.Services.AddAutoMapper(typeof(UserProfile));
            builder.Services.AddAutoMapper(typeof(CourseProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ChoiceProfile).Assembly);

            //builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            //builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<CourseService>();
            builder.Services.AddScoped<CourseRepository>();
            builder.Services.AddScoped<ChoiceService>();
            builder.Services.AddScoped<ChoiceRepository>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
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
}
