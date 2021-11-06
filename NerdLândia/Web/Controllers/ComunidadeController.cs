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
using Microsoft.AspNetCore.Authorization;


namespace Web.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class ComunidadeController : Controller
    {
        readonly ITMDBService _tmdbService;
        readonly IUsuarioService _usuarioService;

        public ComunidadeController(ITMDBService tmdbService, IUsuarioService usuarioS)
        {
            _tmdbService = tmdbService;
            this._usuarioService = usuarioS;
        }

          public async Task<IActionResult> Lista()
        {

            return Json(new
            {
                aaData = await this._usuarioService.TodosUsuarios()
            });
        }



        public async Task<IActionResult> Index()
        {
            var FilmesEmAlta = await this._tmdbService.EmAlta();

            return View("Comunity",FilmesEmAlta);
        }

    }
}