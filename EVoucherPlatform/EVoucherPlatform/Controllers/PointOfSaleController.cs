using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using ThePlatformCore.Models;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public class PointOfSaleController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public BSAB_RegulatGen.BSABEntities db { get; set; }   
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
		SignInManager<IdentityUser> SignInManager { get; set; }
		public PointOfSaleController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager) {
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager;      
            var User = SignInManager.Context.User;		
		}
        // GET: ModuleController
        public ActionResult Index(string name, int count)
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/LandingPage");
            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            AppUser = db.users.Single(f => f.username == User.Identity.Name);

            if (sessions.ContainsKey("CURRENT_USER_ID"))
            {
                sessions["CURRENT_USER_ID"] = AppUser.id.ToString();
            }
            else
            {
                sessions.Add("CURRENT_USER_ID", AppUser.id.ToString());
            }
            if (sessions.ContainsKey("CURRENT_USER_ROLES"))
            {
                sessions["CURRENT_USER_ROLES"] = AppUser.roles;
            }
            else
            {
                sessions.Add("CURRENT_USER_ROLES", AppUser.roles);
            }

            if (sessions.ContainsKey("CURRENT_USER_PROFILE_ID"))
            {
                var upid = Convert.ToInt32(sessions["CURRENT_USER_PROFILE_ID"]);
                var up = db.user_profiles.Single(f => f.id == upid);
                model.User_Profiles = up;
                model.Entity = db.entities.Single(f => f.id == up.entity);
            }

            var reports = new List<system_reports>();
            foreach (var r in db.system_reports.Where(f => f.is_deleted == false && f.status == "Active"))
            {
                if (Helper.IsInRole(AppUser.roles, r.roles))
                {
                    reports.Add(r);
                }
            }


            model.Reports = reports;


            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
            model.Module = db.modules.Single(f => f.slug == "system_menus");
            model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            model.Title = model.Page.name + " - " + model.Module.name;
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);
            model.Db = db;
            return View(model);
        }

    }
}
