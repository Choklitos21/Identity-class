using IdentityCore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityCore.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public AccountController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // -------------------------------------------------------
    // REGISTRO
    // -------------------------------------------------------
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // Determinar el valor del claim según el departamento
        var valorCargo = model.Departamento == "Supervisión" ? "Supervisor" : "Tecnico";

        // Agregar el claim personalizado al usuario recién creado
        await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim("cargo", valorCargo));

        // Guardar el nombre como claim también (opcional pero útil)
        await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim("nombre", model.Nombre));

        // Iniciar sesión automáticamente después del registro
        await _signInManager.SignInAsync(user, isPersistent: false);

        return RedirectToAction("Index", "Ticket");
    }

    // -------------------------------------------------------
    // LOGIN
    // -------------------------------------------------------
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            isPersistent: false,
            lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Email o contraseña incorrectos");
            return View(model);
        }

        return RedirectToAction("Index", "Ticket");
    }

    // -------------------------------------------------------
    // LOGOUT
    // -------------------------------------------------------
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // -------------------------------------------------------
    // ACCESO DENEGADO
    // -------------------------------------------------------
    [HttpGet]
    public IActionResult AccessDenied() => View();
}