using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
using Repositorys;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Web.Controllers
{
   [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _UsuarioService;
        private readonly IListaUsuarioService _listaUsuarioService;
        readonly IAmigosService _amigosService;

        public UsuariosController(IUsuarioService UsuarioService, 
        IListaUsuarioService listausuario, IAmigosService amigosService)
        {
            _UsuarioService = UsuarioService;
            _listaUsuarioService = listausuario;
            _amigosService = amigosService;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _UsuarioService.GetAll());
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Amigos()
        {
            return Json(new
            {
                aaData = this._UsuarioService.Amigos()
            });
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> AddAmigo(int AmigoId)
        {
            if (this._amigosService.GetByFilter(o => o.AmigoId == AmigoId && o.UsuarioId == GlobalFunctions.LoggedUserId ).Any())
                return Json(new { success = false, message = "Amigo já adiconado! 😉" });

            return Json(new { success = await _amigosService.Save(new Amigo { AmigoId = AmigoId, 
            UsuarioId = GlobalFunctions.LoggedUserId }) });
        }

        [HttpPost]
        public async Task<IActionResult> GetModals(string ModalName = "", int? id = null)
        {

            switch (ModalName)
            {
                case "new":
                    ViewBag.Details = false;
                    return PartialView("Create");

                case "Edit":
                    ViewBag.Details = false;
                    return PartialView("Create", await this._UsuarioService.GetById((int)id));
                case "Details":
                    ViewBag.Details = true;
                    return PartialView("Create", await this._UsuarioService.GetById((int)id));
                default:
                    return Json(new { result = "Not Found" });
            }
        }

        [AllowAnonymous]
        // GET: Generos/Create
        public IActionResult Create()
        {
            ViewBag.Details = false;
            ViewBag.cadastro = true;
            return View();
        }

        // POST: Generos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Edit(Usuario usuario, List<IFormFile> picture)
        {
            if ((!this._UsuarioService.GetByFilter(o => o.Email.Trim()
            .Equals(usuario.Email.Trim(), StringComparison.CurrentCultureIgnoreCase) || o.Nome.Trim().Equals(usuario.Nome.Trim()
            , StringComparison.OrdinalIgnoreCase)).Any() || usuario.Id > 0))
            {
                var file = picture.FirstOrDefault();

                if (file != null)
                {
                    string filePath = @"wwwroot/Fotos de Perfil/";
                    string filename = Path.GetRandomFileName().Replace(".", "") + Path.GetExtension(file.FileName);
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }

                    using (var stream = System.IO.File.Create(Path.Combine(filePath, filename)))
                    {
                        await file.CopyToAsync(stream);
                        usuario.Foto = Path.Combine(filePath, filename);

                        LoadClaims(usuario);
                    }
                }
                if (usuario.Id == 0)
                    usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
                else
                {

                    var user = await this._UsuarioService.GetById(usuario.Id);

                    bool isSenhaOk = false;

                    try
                    {
                        isSenhaOk = BCrypt.Net.BCrypt.Verify(usuario.Senha, user.Senha);
                    }
                    catch { }

                    if (!isSenhaOk)
                        return Json(new { success = false, message = "Senha Invalida! 😐" });
                    else
                        usuario.Senha = user.Senha;

                }

                return Json(new { success = await _UsuarioService.Save(usuario) });
            }

            return Json(new { success = false });
        }

        // GET: Generos/Create
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }



        public async Task<IActionResult> Lista()
        {
            return Json(new
            {
                aaData = await this._UsuarioService.Lista()
            });
        }

        // POST: Generos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Login([Bind("Email,Senha")] Usuario usuario)
        {
            var user = _UsuarioService.GetByFilter(o => o.Email.Equals(usuario.Email, StringComparison.OrdinalIgnoreCase))
            .FirstOrDefault();

            if (user == null)
            {
                ViewBag.MSG = "Usuário e/ou Senha inválidos! 🙄";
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
                LoadClaims(user);
                return Redirect("/");
            }

            ViewBag.MSG = "Usuário e/ou Senha inválidos! 🙄";
            return View();
        }

        async void LoadClaims(Usuario user)
        {
            if(user.Id == 0)
                return;

            if (User?.Claims?.ElementAtOrDefault(1)?.Value?.Trim().ToLower() == user.Email.Trim().ToLower() || User.Claims.ElementAtOrDefault(1) == null)
            {
                if (User.Claims?.ElementAtOrDefault(1) != null)
                    await HttpContext.SignOutAsync();


                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Nome),
                    new Claim(ClaimTypes.NameIdentifier, user.Email),
                    new Claim(ClaimTypes.Role, user.Perfil.ToString()),
                    new Claim ("Foto", user.Foto ?? " ")
                };

                var userIdentity = new ClaimsIdentity(claims, "login");

                ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);

                var props = new AuthenticationProperties
                {
                    AllowRefresh = true,
                    ExpiresUtc = DateTime.Now.ToLocalTime().AddHours(3),
                    IsPersistent = true
                };

                GlobalFunctions.LoggedUserId = user.Id;

                await HttpContext.SignInAsync(principal, props);
            }
        }



        [HttpDelete]
        public async Task<IActionResult> Deletar(int id)
        {
            var item = await this._UsuarioService.GetById(id);
            if (item.Foto != null)
                System.IO.File.Delete(item.Foto);
                // Da pra melhorar habilitando delete cascade no entity, mas fiquei sem tempo de procurar como faz rs
            
            var amigos = this._amigosService.GetByFilter(o=> o.UsuarioId == id).ToList();
            await this._amigosService.DeleteRange(amigos);
            var lista = this._listaUsuarioService.GetByFilter(o => o.UsuarioId == id).ToList();
            await this._listaUsuarioService.DeleteRange(lista);

            bool success = await this._UsuarioService.Delete(id);

            return Json(new { result = success });
        }

        [HttpDelete]
        [AllowAnonymous]
        public async Task<IActionResult> DeletarAmigo(int AmigoId)
        {
           
           bool success= await  this._amigosService.Delete(this._amigosService.GetByFilter(o=> o.AmigoId == AmigoId
            && o.UsuarioId == GlobalFunctions.LoggedUserId).First().Id);

            return Json(new { success = success});
        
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