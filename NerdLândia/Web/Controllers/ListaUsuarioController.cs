using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Repositorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Controllers
{
    [Authorize(Roles ="Administrador")]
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

        public IActionResult Lista(int? FiltrarGenero = null, string MostrarPor = "", int Status = 0)
        {
            return Json(new
            {
                aaData = this._ListaUsuarioService.Lista(FiltrarGenero, MostrarPor, Status)
            });
        }

        [HttpPost]
        public async Task<IActionResult> GetModals(string ModalName = "", int? id = null)
        {
            switch (ModalName)
            {
                case "Edit":
                    ViewBag.Details = false;
                    return PartialView("_Edit", await this._ListaUsuarioService.GetById((int)id));
                case "Details":
                    ViewBag.Details = true;
                    return PartialView("_Edit", await this._ListaUsuarioService.GetById((int)id));
                default:
                    return Json(new { result = "Not Found" });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Editar(ListaUsuario item)
            =>Json(new { result = await this._ListaUsuarioService.Save(item) });

        [HttpDelete]
        public async Task<IActionResult> Deletar(int id) =>
            Json(new { result = await this._ListaUsuarioService.Delete(id) });

    }
}
