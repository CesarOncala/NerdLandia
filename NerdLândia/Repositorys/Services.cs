using System;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repositorys;
using Microsoft.AspNetCore.Http;

namespace Repositorys
{
    public static class Services
    {
        public static void ConfigureServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddDbContext<ApplicationDBContext>(o => o.UseMySql(
             Configuration.GetConnectionString("Default"),
            new MySqlServerVersion(new Version(8, 0, 11))));

            services.AddScoped<IIGDBService, IGDBRepository>();
            services.AddScoped<ITMDBService, TMDBRepository>();
            services.AddScoped<IGenerosService,GenerosRepository>();
            services.AddScoped<IListaUsuarioService, ListaUsuarioRepository>();
            services.AddScoped<IUsuarioService, UsuarioRepository>();
            services.AddScoped<IAmigosService,AmigosRepository>();
            services.AddScoped<IRelatorioService,RelatorioRepository>();

            
        }
    }
}
