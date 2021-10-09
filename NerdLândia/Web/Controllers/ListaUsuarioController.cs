using Microsoft.AspNetCore.Mvc;
using Repositorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ListaUsuarioController : Controller
    {
        readonly IListaUsuarioService _ListaUsuarioService;

        public ListaUsuarioController(IListaUsuarioService listaUsuarioService)
        {
            _ListaUsuarioService = listaUsuarioService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Lista(int? FiltrarGenero = null, string MostrarPor = "", string Status = "")
        {
            return Json(new
            {
                aaData = this._ListaUsuarioService.Lista()
            });
        }

    }
}
