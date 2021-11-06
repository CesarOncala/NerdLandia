using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using Repositorys;

namespace Web.Controllers
{
   // [Authorize(Roles = "Admin,User")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IIGDBService _igbdService;
        private readonly ITMDBService _ITMDbService;
        private readonly IListaUsuarioService _listaUsuarioService;
        public HomeController(ILogger<HomeController> logger, ITMDBService ITMDbService, IIGDBService IGDBService, IListaUsuarioService listausuario)
        {
            // Teste
            _ITMDbService = ITMDbService;
            _igbdService = IGDBService;
            _logger = logger;
            _listaUsuarioService = listausuario;
        }

        public IActionResult Index()
        {
           return RedirectToAction("Index", "Comunidade");
        }

        [AllowAnonymous]
        public async Task<IActionResult> Search(string search)
        {

            var games = await _ITMDbService.Search(search);
            var diversos = await _igbdService.VisualizationSearch(search);

            ArrayList items = new ArrayList();

            items.AddRange(games.results);
            items.AddRange(diversos);

            ViewBag.items = items;

            return View();
        }

        public IActionResult Suporte()
        {
            return View();
        }

        public IActionResult Perfil(){
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
