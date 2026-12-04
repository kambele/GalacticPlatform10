using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ThePlatformCore.Models;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ThePlatformCore.ViewModel;
using System.Text.Json;
using ThePlatformCore.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ThePlatformCore.Controllers
{
    [Authorize]
    public partial class AccountController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public BSABEntities db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }
        public BSAB_RegulatGen.entity Entity { get; set; }
        public AccountController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager)
        {
            _logger = logger;
            
            userManager = _userManager;
            SignInManager = _SignInManager;
            var User = SignInManager.Context.User;
			
        }

        [HttpGet]
        public async Task<IActionResult> ContinueSignIn(string? returnUrl = null)
        {
            var session = HttpContext.Session;
            var destination = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
            if (!EntityProfileSession.HasWorkspace(session))
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = destination });

            using var database = new BSABEntities(session.GetString("ConnectionString"));
            var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
            if (user == null)
            {
                var identity = await userManager.GetUserAsync(User);
                if (identity != null && string.Equals(identity.UserName, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
                    user = EntityProfileSession.EnsurePlatformUser(database, identity);
            }
            if (user == null)
            {
                EntityProfileSession.ClearIdentity(session);
                return RedirectToAction(nameof(SelectProfile), new { returnUrl = destination });
            }

            if (!string.Equals(session.GetString("CURRENT_USERNAME"), user.username, StringComparison.OrdinalIgnoreCase))
                EntityProfileSession.ClearIdentity(session);
            EntityProfileSession.SetIdentity(session, user);
            LoadSignInSettings(session, user.id);

            var profiles = EntityProfileSession.LoadProfiles(database, user);
            if (profiles.Count == 0)
                profiles = EntityProfileSession.EnsureFirstProfile(database, user);

            var selected = EntityProfileSession.ResolveSelection(profiles, session.GetString(EntityProfileSession.ProfileId));
            if (selected != null) return EnterProfile(selected, destination);

            EntityProfileSession.ClearSelection(session);
            session.SetString("ReturnUrl", destination);
            return RedirectToAction(nameof(SelectProfile), new { returnUrl = destination });
        }

        [HttpGet]
        public IActionResult SelectProfile(string? returnUrl = null)
        {
            var session = HttpContext.Session;
            var destination = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl ?? session.GetString("ReturnUrl"));
            if (!EntityProfileSession.HasWorkspace(session))
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = destination });

            using var database = new BSABEntities(session.GetString("ConnectionString"));
            var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
            ViewData["ProfileLogo"] = database.system_setting.FirstOrDefault()?.logo;
            return View(new ModuleViewModel
            {
                ReturnUrl = destination,
                AppUser = user,
                Profiles = user == null ? new List<Profile>() : EntityProfileSession.LoadProfiles(database, user)
            });
        }

        [HttpGet, ActionName(nameof(SetProfile))]
        public IActionResult ChooseProfile(string? returnUrl = null, string? return_url = null) =>
            RedirectToAction(nameof(SelectProfile), new { returnUrl = returnUrl ?? return_url });

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult SetProfile(long profileID, string? returnUrl = null)
        {
            var session = HttpContext.Session;
            var destination = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl ?? session.GetString("ReturnUrl"));
            if (!EntityProfileSession.HasWorkspace(session))
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = destination });

            using var database = new BSABEntities(session.GetString("ConnectionString"));
            var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
            var selected = user == null ? null : EntityProfileSession.FindProfile(database, user, profileID);
            if (selected == null) return NotFound();

            if (!string.Equals(session.GetString("CURRENT_USERNAME"), user!.username, StringComparison.OrdinalIgnoreCase))
                EntityProfileSession.ClearIdentity(session);
            LoadSignInSettings(session, user.id);
            return EnterProfile(selected, destination);
        }

        private IActionResult EnterProfile(Profile selected, string destination)
        {
            var session = HttpContext.Session;
            if (session.GetString(EntityProfileSession.ProfileId) != selected.UserProfile.id.ToString())
                EntityProfileSession.ClearSelection(session);

            EntityProfileSession.Select(session, selected);
            if (selected.UserProfile.profile_completed == true)
            {
                session.Remove("ReturnUrl");
                return LocalRedirect(destination);
            }

            session.SetString("ReturnUrl", destination);
            return RedirectToPage("/Account/CompleteSetup", new { area = "Identity", returnUrl = destination });
        }

        private void LoadSignInSettings(ISession session, long userId)
        {
            if (session.GetString("SYSTEM_SETTING_APPLICATION_NAME") != null) return;
            try
            {
                var connection = session.GetString("ConnectionStringIdentity");
                Load("SELECT TOP 1 * FROM system_setting", "SYSTEM_SETTING_");
                Load("SELECT TOP 1 * FROM users WHERE id = " + userId, "USER_");

                void Load(string query, string prefix)
                {
                    var data = DatabaseHelp.GetQueryDatatable(query, connection);
                    if (data == null || data.Rows.Count == 0) return;
                    foreach (System.Data.DataColumn column in data.Columns)
                    {
                        var name = column.ColumnName.ToUpperInvariant();
                        if (prefix == "USER_" && (name == "IS_ADMIN" || name.Contains("PASSWORD") || name.Contains("TOKEN"))) continue;
                        session.SetString(prefix + name, data.Rows[0][column]?.ToString() ?? string.Empty);
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogDebug(exception, "Optional sign-in settings could not be loaded.");
            }
        }

		[HttpGet]
		public IActionResult SetModule(int moduleID)
		{

			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			try
			{
				AppUser = db.users.Single(f => f.username == User.Identity.Name);

			}
			catch (Exception e)
			{
				var u = new BSAB_RegulatGen.user();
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
			if (moduleID != 0)
			{
				var profile = db.system_components.Single(f => f.id == moduleID);

				if (profile != null)
				{
					HttpContext.Session.SetString("CURRENT_USER_MODULE_ID", profile.id.ToString());
					return Redirect("/LandingPage");

				}
				else
				{
					return Redirect("~/Error/NotFound");
				}

			}
			else
			{
				return Redirect("~/Error/NotFound");
			}





		}



		public IActionResult UserProfile()
		{


			AccountViewModel model = new AccountViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			if (!sessions.ContainsKey("ConnectionString"))
			{
				return Redirect("/identity/Account/Login?ReturnUrl=/Account/ManageUser");
			}

			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			try
			{
				AppUser = db.users.Single(f => f.username == User.Identity.Name);

			}
			catch (Exception e)
			{
				var u = new BSAB_RegulatGen.user();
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

			model.Id = AppUser.id.ToString();
			model.Module = db.modules.Single(f => f.slug == "users");
			model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
			model.Page = model.Module.module_pages.Where(f => f.name == "Manage User Account").First();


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
			model.Session = sessions;
			model.AppUser = AppUser;
			model.Db = db;
			model.ReturnUrl = Url.Action("UserProfile", "Account");
			//model.ReturnUrl = "";
			return View(model);

		}

		public IActionResult ManageProfile(int profileID)
        {


            AccountViewModel model = new AccountViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Account/ManageProfile");
            }

            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            try
            {
                AppUser = db.users.Single(f => f.username == User.Identity.Name);

            }
            catch (Exception e)
            {
                var u = new BSAB_RegulatGen.user();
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

            model.Id = sessions["CURRENT_USER_ENTITY_ID"].ToString();
            model.Module = db.modules.Single(f => f.slug == "entities");
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.Page = model.Module.module_pages.Where(f => f.page_type_id == 2).First();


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
            model.Session = sessions;
            model.AppUser = AppUser;
            model.Db = db;
            model.ReturnUrl = Url.Action("ManageProfile", "Account");
            //model.ReturnUrl = "";
            return View(model);

        }

        public IActionResult Profile(int profileID)
		{


			AccountViewModel model = new AccountViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Account/Profile");
            }

            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			try
			{
				AppUser = db.users.Single(f => f.username == User.Identity.Name);

			}
			catch (Exception e)
			{
				var u = new BSAB_RegulatGen.user();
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

			model.Id = sessions["CURRENT_USER_ENTITY_ID"].ToString();
			model.Module = db.modules.Single(f => f.slug == "entities");
			model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
			model.Page = model.Module.module_pages.Where(f => f.page_type_id == 2).First();
			
			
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
			model.Session = sessions;
			model.AppUser = AppUser;
			model.Db = db;
			model.ReturnUrl = Url.Action("Profile", "Account");
			//model.ReturnUrl = "";
			return View(model);

		}
        public IActionResult CompleteSetup(int profileID)
        {


            AccountViewModel model = new AccountViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Account/Profile");
            }

            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            try
            {
                AppUser = db.users.Single(f => f.username == User.Identity.Name);

            }
            catch (Exception e)
            {
                var u = new BSAB_RegulatGen.user();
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

            model.Id = sessions["CURRENT_USER_ENTITY_ID"].ToString();
            model.Module = db.modules.Single(f => f.slug == "entities");
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.Page = model.Module.module_pages.Where(f => f.page_type_id == 2).First();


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
            model.Session = sessions;
            model.AppUser = AppUser;
            model.Db = db;
            model.ReturnUrl = Url.Action("LandingPage", "Home");
            //model.ReturnUrl = "";
            return View(model);

        }



        public IActionResult SystemSetting()
		{


			AccountViewModel model = new AccountViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Account/SystemSetting");
            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			try
			{
				AppUser = db.users.Single(f => f.username == User.Identity.Name);

			}
			catch (Exception e)
			{
				var u = new BSAB_RegulatGen.user();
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

			model.Id = "1";
			model.Module = db.modules.Single(f => f.slug == "system_setting");
			model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
			model.Page = model.Module.module_pages.Where(f => f.page_type_id == 2).First();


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
			model.Session = sessions;
			model.AppUser = AppUser;
			model.Db = db;
			model.ReturnUrl = Url.Action("SystemSetting", "Account");
			//model.ReturnUrl = "";
			return View(model);

		}

        public IActionResult Subscriptions()
        {


            AccountViewModel model = new AccountViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Account/ManageProfile");
            }

            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            try
            {
                AppUser = db.users.Single(f => f.username == User.Identity.Name);

            }
            catch (Exception e)
            {
                var u = new BSAB_RegulatGen.user();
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

            model.Id = sessions["CURRENT_USER_ENTITY_ID"].ToString();
            model.Module = db.modules.Single(f => f.slug == "entities");
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.Page = model.Module.module_pages.Where(f => f.page_type_id == 2).First();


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
            model.Session = sessions;
            model.AppUser = AppUser;
            model.Db = db;
            model.ReturnUrl = Url.Action("Profile", "Account");
            //model.ReturnUrl = "";
            return View(model);

        }

    }
}
