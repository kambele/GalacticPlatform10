using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using ThePlatformCore.Models;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public class ReportsController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		public BSAB_RegulatGen.BSABEntities db { get; set; }
		public BSAB_RegulatGen.user AppUser { get; set; }
		public UserManager<IdentityUser> userManager { get; set; }
		SignInManager<IdentityUser> SignInManager { get; set; }
		public ReportsController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager)
		{
			_logger = logger;
			userManager = _userManager;
			SignInManager = _SignInManager;
			db = new BSABEntities();
			var User = SignInManager.Context.User;

			AppUser = db.users.Single(f => f.username == User.Identity.Name);






		}
		// GET: ModuleController
		public ActionResult Index(string name, int count)
		{
			ReportViewModel model = new ReportViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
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
			//Dictionary<string, string> forms = new Dictionary<string, string>();
			//foreach (var s in HttpContext.Request.Form)
			//{
			//    forms.Add(s.Key, s.Value);


			//}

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
			model.Title = "Reports";
			return View(model);
		}

		public ActionResult Render(string name, string menu)
		{
			ReportViewModel model = new ReportViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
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

			model.Session = sessions;
			model.Form = new Dictionary<string, string>();
			model.AppUser = AppUser;

			model.Report = db.system_reports.Single(f => f.report_name == name);
			model.Title = model.Report.report_name;
			model.ReturnUrl = "/Reports/Render/?name=" + name;

			return View(model);
		}

		public ActionResult RenderResult(string name, string menu)
		{
			ReportViewModel model = new ReportViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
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

			model.Session = sessions;
			model.Form = new Dictionary<string, string>();
			model.AppUser = AppUser;

			model.Report = db.system_reports.Single(f => f.report_name == name);
			model.Title = model.Report.report_name;
			model.ReturnUrl = "/Reports/Render/?name=" + name;



			return View(model);
		}
		// GET: ModuleController/Details/5




		// POST: ModuleController/Delete/5
		[HttpPost]

		public ActionResult ReportFilter([FromForm] IFormCollection collection)
		{

			Dictionary<string, string> Request = new Dictionary<string, string>();

			var removes = new List<string>();

			foreach (var s in HttpContext.Session.Keys)
			{
				if (s.StartsWith("filter_" + collection["data"]))
				{
					removes.Add(s);
				}
			}
			foreach (var s in removes) { 
				HttpContext.Session.Remove(s);
			}

			var return_url = "";
			foreach (var r in collection)
			{
				HttpContext.Session.SetString(r.Key, r.Value.ToString());

				if (r.Key == "return_url")
				{
					return_url = r.Value.ToString();
				}
			}

			return Redirect(return_url);
		}
	
	
	}
}
