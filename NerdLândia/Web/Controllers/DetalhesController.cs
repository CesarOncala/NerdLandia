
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
    public class DetalhesController : Controller
    {
        private readonly IIGDBService _igbdService;
        private readonly ITMDBService _ITMDbService;

public DetalhesController (ITMDBService ITMDbService, IIGDBService IGDBService)
{
    
}

public async Task <IActionResult> Index(int id)
{
    var item = await _igbdService.GetItem (id);
    
    return View (item);
}
    }
}
