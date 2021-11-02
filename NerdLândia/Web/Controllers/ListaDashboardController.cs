using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using Repositorys;


namespace Web.Controllers
{
    public class ListaDashboardController : Controller
    {
        readonly IListaUsuarioService _ListaUsuarioService;
        readonly ITMDBService _tmdbService;

        public ListaDashboardController(IListaUsuarioService listaUsuarioService, ITMDBService tmdbService)
        {
            _ListaUsuarioService = listaUsuarioService;
            _tmdbService = tmdbService;
        }

        public async Task<IActionResult> Inicio()
        {
             var FilmesEmAlta =  await this._tmdbService.EmAlta();

             ViewBag.FilmesEmAlta = FilmesEmAlta;

            return View(this._ListaUsuarioService.Favoritos());
        }        
    }
}