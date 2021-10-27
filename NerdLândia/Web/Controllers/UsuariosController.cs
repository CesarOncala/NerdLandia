using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Repositorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Web.Controllers
{
    [Authorize(Roles ="Administrador")]
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _UsuarioService;

        public UsuariosController(IUsuarioService UsuarioService)
        {
            _UsuarioService = UsuarioService;
        }
        public async Task<IActionResult> Index()
        {
            //return View(await _UsuarioService.GetAll());
            return View("cadastro");
        }

        // GET: Generos/Create
        [AllowAnonymous]
        public IActionResult Create()
        {
            return View("cadastro");
        }

        // POST: Generos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Email,Senha,Perfil")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
                await _UsuarioService.Save(usuario);
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }


        // GET: Generos/Create
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View("login");
        }

        // POST: Generos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Login([Bind("Email,Senha")] Usuario usuario)
        {
            return Json(new{p=usuario});
            var user = await _UsuarioService.GetById(usuario.Id);

            if (user == null)
            {
                ViewBag.MSG = "Usuário e/ou Senha inválidos!";
                return View();
            }

            bool isSenhaOk = false;


            try
            {
                isSenhaOk = BCrypt.Net.BCrypt.Verify(usuario.Senha, user.Senha);
            }
            catch { }

            if (isSenhaOk)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Nome),
                    new Claim(ClaimTypes.NameIdentifier, user.Email),
                    new Claim(ClaimTypes.Role, user.Perfil.ToString()),
                };

                var userIdentity = new ClaimsIdentity(claims, "login");

                ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);

                var props = new AuthenticationProperties
                {
                    AllowRefresh = true,
                    ExpiresUtc = DateTime.Now.ToLocalTime().AddHours(3),
                    IsPersistent = true
                };

                await HttpContext.SignInAsync(principal, props);

                return Redirect("/");
            }

            ViewBag.MSG = "Usuário e/ou Senha inválidos!";
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Usuarios");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}