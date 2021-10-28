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
    public class RelatorioController : Controller
    {
          public IActionResult relatorio()
        {       
           return View();
        }

    }
}