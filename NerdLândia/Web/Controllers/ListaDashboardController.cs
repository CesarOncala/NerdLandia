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
    public class ListaDashboardController : Controller
    {
        readonly IListaUsuarioService _ListaUsuarioService;


        public ListaDashboardController(IListaUsuarioService listaUsuarioService)
        {
            _ListaUsuarioService = listaUsuarioService;
        }

        public async Task<IActionResult> Inicio()
        {
           return View(this._ListaUsuarioService.Favoritos());
        }        
    }
}