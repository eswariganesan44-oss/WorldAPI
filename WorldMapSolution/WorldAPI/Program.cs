
using Microsoft.EntityFrameworkCore;
using Serilog;
using WorldAPI.Common;
using WorldAPI.Data;
using WorldAPI.Repository;
using WorldAPI.Repository.IRepository;

namespace WorldAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            #region Configure CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CustomPolicy",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader();
                    });
            });
            #endregion
            #region Configure Database Context

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));
            #endregion

            #region Configure AutoMapper
            builder.Services.AddAutoMapper(typeof(MappingProfile));
            #endregion
           
            #region
            // Configure Repository Dependency Injection
            builder.Services.AddTransient<ICountryRepository, CountryRepository>();
            builder.Services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            // Configure Repository Dependency Injection
            builder.Services.AddTransient<IStatesRepository, StatesRepository>();
            #endregion

            #region Configure serilog

            builder.Host.UseSerilog((context, config) =>
               {
                   config.WriteTo.File("Logs/log.txt", rollingInterval:RollingInterval.Day);
                if(context.HostingEnvironment.IsProduction()==false)
                       {
                          config.WriteTo.Console();
                   }
               });

            #endregion


            builder.Services.AddControllers();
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

            app.UseCors("CustomPolicy");

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
