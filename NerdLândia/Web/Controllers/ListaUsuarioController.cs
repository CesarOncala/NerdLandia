using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Models;
using Repositorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace Web.Controllers
{
   // [Authorize(Roles = "Admin,User")]
    public class ListaUsuarioController : Controller
    {
        readonly IListaUsuarioService _ListaUsuarioService;
        readonly IGenerosService _generosService;
        public ListaUsuarioController(IListaUsuarioService listaUsuarioService, IGenerosService generos)
        {
            _ListaUsuarioService = listaUsuarioService;

            _generosService = generos;
        }

        public async Task<IActionResult> Index(int? AmigoId = null)
        {
            ViewBag.Generos = (await this._generosService.GetAll())
            .Select(o => new SelectListItem { Text = o.Genero, Value = o.Genero })
            .ToList();
            ((List<SelectListItem>)ViewBag.Generos).OrderBy(o => o.Text);
            ((List<SelectListItem>)ViewBag.Generos).Insert(0, new SelectListItem { Selected = true, Value = "All", Text = "Todos" });

            ViewBag.AmigoId = AmigoId;

            return View();
        }

        public IActionResult Lista(string FiltrarGenero = null, string MostrarPor = "", int Status = 0, int? AmigoId = null)
        {
            return Json(new
            {
                aaData = this._ListaUsuarioService.Lista(FiltrarGenero, MostrarPor, Status, AmigoId)
            });
        }


        [HttpPost]
        public async Task<IActionResult> GetModals(string ModalName = "", int? id = null)
        {
            ViewBag.Generos = (await this._generosService.GetAll())
              .Select(o => new SelectListItem { Text = o.Genero, Value = o.Genero })
              .ToList();
            ((List<SelectListItem>)ViewBag.Generos).OrderBy(o => o.Text);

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
        public async Task<IActionResult> Editar(ListaUsuario item){

                item.UsuarioId = GlobalFunctions.LoggedUserId;

           return Json(new { result = await this._ListaUsuarioService.Save(item) });
        }

        [HttpDelete]
        public async Task<IActionResult> Deletar(int id) =>
            Json(new { result = await this._ListaUsuarioService.Delete(id) });

    }
}
