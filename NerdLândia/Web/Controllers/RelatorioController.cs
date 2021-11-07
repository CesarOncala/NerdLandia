using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Repositorys;
namespace Web.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class RelatorioController : Controller
    {

        private readonly IRelatorioService relatorioService;

        public RelatorioController(IRelatorioService relatorio)
        {
            relatorioService = relatorio;
        }

        public IActionResult relatorio()
        {
            var items =  this.relatorioService.ItemsRelatorio();
            ViewBag.CincoEstrelas = items.Total5Estrelas;
            ViewBag.TotalAvaliacoes = items.TotaldeAvaliacoes;
            ViewBag.GraficoBarras = items.top10MaisBemAvalliados;
            ViewBag.GraficoGeneros = items.CategoriasMaisNotaveis;
            
            return View();
        }


    }
}