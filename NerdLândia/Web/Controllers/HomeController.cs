using System;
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
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IIGDBService _igbdService;
        private readonly ITMDBService _ITMDbService;
        public HomeController(ILogger<HomeController> logger, ITMDBService ITMDbService ,  IIGDBService IGDBService)
        {
            // Teste
            _igbdService = IGDBService;
            _logger = logger;
            _ITMDbService = ITMDbService;
        }

        public IActionResult Index()
        {       
           return View();
        }

        public IActionResult Search(string search){
            
          
            ViewBag.IGBD =   _igbdService.VisualizationSearch(search);

            return View("Suporte");
        }

        public IActionResult Suporte()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
