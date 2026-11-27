using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ThePlatformCore.Models;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ThePlatformCore.ViewModel;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ThePlatformCore.Controllers
{
    [Authorize]
    public class ErrorController : Controller
    {
        private readonly ILogger<HomeController> _logger;
       
        public ErrorController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager)
        {
            _logger = logger;
            
        }

        [HttpGet]
        public IActionResult NotFound()
        {
            
            return View();
        }

    }
}