using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ThePlatformCore.Models;
using BSAB_Regulat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
       public BSABEntities db { get; set; }
        public BSAB_Regulat.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }

        public HomeController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager)
        {
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager;
           
        }

        
        public IActionResult Index()
        {
			ModuleViewModel model = new ModuleViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
            db = new BSABEntities(BSAB_Regulat.Helper.GetSessionConnectionString(sessions));
            var User = SignInManager.Context.User;
            try
            {
                AppUser = db.users.Single(f => f.username == User.Identity.Name);

            }
            catch (Exception e)
            {
                var u = new BSAB_Regulat.user();
                u.username = User.Identity.Name;
                u.email_address = u.username;
                u.date_created = DateTime.Now;
                u.is_deleted = false;
                u.is_admin = false;
                u.last_login = DateTime.Now;
                u.status = "Active";
                u.is_sync = true;
                db.users.Add(u);
                db.SaveChanges();
                AppUser = db.users.Single(f => f.username == User.Identity.Name);
                var accountModule = db.modules.Single(f => f.slug == "accounts");
                var dick = new List<FormValue>();
                dick.Add(new FormValue("account_number", Convert.ToString((103000000) + (AppUser.id))));
                dick.Add(new FormValue("user", AppUser.id.ToString()));
                dick.Add(new FormValue("balance", "0"));
                dick.Add(new FormValue("commission", "0"));
                dick.Add(new FormValue("points", "0"));
                Helper.CreateModuleData(accountModule, 0, "", dick);
            }
            model.Session = sessions;
			model.Form = null;
			model.AppUser = AppUser;

            model.Title = "Welcome";
            model.Db = db;
            model.Id = HttpContext.Session.GetInt32("CURRENT_USER_ID").ToString();
            //return View(model);

            return Redirect("/LandingPage");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}