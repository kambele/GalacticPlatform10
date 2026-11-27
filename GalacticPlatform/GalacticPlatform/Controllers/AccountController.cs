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
    public class AccountController : Controller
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
        public IActionResult SelectProfile()
        {
            ModuleViewModel model = new ModuleViewModel();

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






			model.ReturnUrl = "/";
            model.Id = AppUser.id.ToString();
            model.AppUser = AppUser;
            var up = db.user_profiles.Where(f => f.user == model.AppUser.id).ToList();
            model.Profiles = new List<Profile>();
            model.Db = db;
            foreach (var p in up)
            {
                var profile = new Profile();
                profile.UserProfile = p;
                profile.User = db.users.Single(f => f.id == p.user);
                profile.Entity = db.entities.Single(f => f.id == p.entity);
                model.Profiles.Add(profile);
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult SetProfile(int profileID)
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
			if (profileID != 0)
            {
                var profile = db.user_profiles.Single(f => f.id == profileID);

                if (profile != null)
                {
                    HttpContext.Session.SetString("CURRENT_USER_PROFILE_ID", profile.id.ToString());
					HttpContext.Session.SetString("CURRENT_USER_ID", AppUser.id.ToString());
					HttpContext.Session.SetString("CURRENT_USERNAME", AppUser.username);
					HttpContext.Session.SetString("CURRENT_USER_ROLES", AppUser.roles);
					if (AppUser.is_admin == true)
					{
						HttpContext.Session.SetString("USER_IS_ADMIN", "1");
					}
					else
					{
						HttpContext.Session.SetString("USER_IS_ADMIN", "0");
					}
					if (profile.entity != null)
                    {
                        var entity = db.entities.Single(f => f.id == profile.entity);
						HttpContext.Session.SetString("CURRENT_USER_ENTITY_ID", profile.entity.ToString());
						HttpContext.Session.SetString("CURRENT_USER_ENTITY_PROFILE_TYPE", entity.profile_type);
					}


                    var returnUrl = HttpContext.Session.GetString("ReturnUrl");
                    if (returnUrl != null && returnUrl != "/Account/SelecProfile")
                    {
                        
                        if (profile.profile_completed == true)
                        {
                            return LocalRedirect(returnUrl);
                        }
                        else
                        {
                            return LocalRedirect("~/Account/Profile");
                        }
                        
                    }
                    else
                    {
                        return Redirect("/LandingPage");
                    }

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