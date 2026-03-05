using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Models;
using TaskManagement.DTO;

public class LoginController : Controller
{
    private readonly SignInManager<User> _signInManager;
    private readonly UserManager<User> _userManager;
    private readonly TokenService _tokenService;

    public LoginController(SignInManager<User> signInManager, UserManager<User> userManager, TokenService tokenService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _tokenService = tokenService;

    }

 

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.Username);

        if (user == null)
            return Unauthorized("Invalid username");

        var result = await _signInManager.PasswordSignInAsync(user, dto.Password, false, false);

        if (!result.Succeeded)
            return Unauthorized("Invalid password");

        return RedirectToAction("Index", "TasksMvc");
    }



}
