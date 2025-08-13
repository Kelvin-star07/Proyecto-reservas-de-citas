
using System.Text;
using Capa_Datos_Reservas;
using Capa_Negocio_Reservass;
using Capa_Negocio_Reservass.Models;
using Capa_Repositorio_Reservass.Clases;
using Capa_Repositorio_Reservass.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace capa_presentacion_Reservas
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

            //configurar Json web token para que funcione en swagger
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Ingrese 'Bearer' [espacio] y luego su token."
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
         {
         {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
        });

            }
            );

            // Configuracion de la conexionDB y dbcontext
            var conn = builder.Configuration.GetConnectionString("Appconnection");
            builder.Services.AddDbContext<ReservasCitasContext>(x => x.UseSqlServer(conn));

            // Cofiguraciones mis servicios de inyecciones de dependecias
            builder.Services.AddScoped<IRegistroUsuarioRepositorio, RegistroUsuarioRepositorio>();
            builder.Services.AddScoped<IConfiguracionReservaRepositorio, ConfiguracionReservaRepositorio>();
            builder.Services.AddScoped<IReservaCitaRepositorio, ReservasCitasRepositorio>();
            builder.Services.AddScoped<IGeneracionSlotRepositorio, GeneracionSlotRepositorio>();
            builder.Services.AddScoped<IEstacionRepositorio, EstacionRepositorio>();
            builder.Services.AddScoped<LogicaEstacion>();
            builder.Services.AddScoped<EstacionRepositorio>();
            builder.Services.AddScoped<LogicaGeneracionToken>();
            builder.Services.AddScoped<LogicaReservaCita>();
            builder.Services.AddScoped<ReservasCitasRepositorio>();
            builder.Services.AddScoped<LogicageneracionSlots>();
            builder.Services.AddScoped<GeneracionSlotRepositorio>();
            builder.Services.AddScoped<LogicaConfiguracionReserva>();
            builder.Services.AddScoped<ConfiguracionReservaRepositorio>();
            builder.Services.AddScoped<RegistroUsuarioRepositorio>();
            builder.Services.AddScoped<LogicaRegistroYLoginUsuario>();



            //Configuracion envio gmail
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));




            // Configuracion del jwt
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {



                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),


                };


                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(context.Exception, "Token inválido");
                        return Task.CompletedTask;
                    }
                };

            });








            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
