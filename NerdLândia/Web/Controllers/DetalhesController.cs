
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Models;
using Repositorys;

using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class DetalhesController : Controller
    {
        private readonly IIGDBService _igbdService;
        private readonly ITMDBService _ITMDbService;

        public DetalhesController(ITMDBService ITMDbService, IIGDBService IGDBService)
        {
            _igbdService = IGDBService;
            _ITMDbService = ITMDbService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(int id, string type)
        {

            if (type == "game")
            {
                ViewBag.type = type;
                var item = await _igbdService.GetItem(id);
                return View(item);
            }
            else
            {
                var item = await _ITMDbService.GetItem(id, type);
                ViewBag.type = "TMDb-"+type;    
                return View("TMDb", item);
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddList(int itemId, string type)
        {
            if (type == "game")
                    return Json(new { success =   await this._igbdService.Save(itemId), message = "Item já adicionado ;)" });
            else
               return Json(new { success =  await this._ITMDbService.Save(itemId,type), message =  "Item já adicionado ;)" });
        }

    }
}