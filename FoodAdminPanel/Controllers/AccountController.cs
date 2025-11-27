using BCrypt.Net;
using FoodAdminPanel.Data;
using FoodAdminPanel.Models;
using FoodAdminPanel.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;   // ✔ Added
using System.IO;
using System.Security.Claims;

namespace FoodAdminPanel.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<AccountController> _logger;   // ✔ Logger

        public AccountController(ApplicationDbContext context,
                                 IWebHostEnvironment env,
                                 ILogger<AccountController> logger)   // ✔ Inject logger
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        // ================= LOGIN =================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = await _context.Users
                        .Include(u => u.UserMaster)
                        .FirstOrDefaultAsync(u => u.Username == model.Username);

                    if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, user.Username),
                            new Claim(ClaimTypes.Role, user.Role),
                            new Claim("FullName", user.UserMaster?.FullName ?? user.Username),
                            new Claim("Email", user.UserMaster?.Email ?? ""),
                            new Claim("Mobile", user.UserMaster?.Mobile ?? ""),
                            new Claim("Address", user.UserMaster?.Address ?? ""),
                            new Claim("ProfileImagePath", user.UserMaster?.ProfileImagePath ?? "/assets/images/istockphoto-1341046662-612x612.jpg")
                        };

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                        if (user.Role == "Admin")
                            return RedirectToAction("Index", "Home");
                        else
                            return RedirectToAction("Dashboard", "Staff");
                    }

                    ViewBag.Error = "Invalid username or password!";
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login for username={username}", model.Username);
                ViewBag.Error = "An unexpected error occurred!";
                return View(model);
            }
        }

        // ================= REGISTER =================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == model.Username);
                    if (existingUser != null)
                    {
                        ViewBag.Error = "Username already exists!";
                        return View(model);
                    }

                    string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

                    string? imagePath = null;

                    if (model.ProfileImage != null && model.ProfileImage.Length > 0)
                    {
                        string uploadDir = Path.Combine(_env.WebRootPath, "uploads");
                        if (!Directory.Exists(uploadDir))
                            Directory.CreateDirectory(uploadDir);

                        string uniqueFileName = Guid.NewGuid() + Path.GetExtension(model.ProfileImage.FileName);
                        string filePath = Path.Combine(uploadDir, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await model.ProfileImage.CopyToAsync(stream);
                        }

                        imagePath = "/uploads/" + uniqueFileName;
                    }

                    string fullName = string.Join(" ", new[]
                    { model.FirstName, model.MiddleName, model.LastName }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));

                    var user = new User
                    {
                        Username = model.Username,
                        PasswordHash = passwordHash,
                        Role = model.Role,
                        CreatedDate = DateTime.Now,
                        UserMaster = new UserMaster
                        {
                            FirstName = model.FirstName,
                            MiddleName = model.MiddleName,
                            LastName = model.LastName,
                            FullName = fullName,
                            Email = model.Email,
                            Mobile = model.Mobile,
                            Address = string.IsNullOrEmpty(model.Address) ? "Not Provided" : model.Address,
                            CreatedDate = DateTime.Now,
                            ProfileImagePath = imagePath
                        }
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, user.Role),
                        new Claim("FullName", user.UserMaster?.FullName ?? user.Username),
                        new Claim("Email", user.UserMaster?.Email ?? ""),
                        new Claim("Mobile", user.UserMaster?.Mobile ?? ""),
                        new Claim("Address", user.UserMaster?.Address ?? ""),
                        new Claim("ProfileImagePath", user.UserMaster?.ProfileImagePath ?? "/assets/images/istockphoto-1341046662-612x612.jpg")
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    TempData["Success"] = "Registration successful!";
                    return View();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during registration for username={username}", model.Username);
                ViewBag.Error = "An unexpected error occurred!";
                return View(model);
            }
        }

        // ================= LOGOUT =================
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during logout");
                return RedirectToAction("Login");
            }
        }

        // ================= ACCESS DENIED =================
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
