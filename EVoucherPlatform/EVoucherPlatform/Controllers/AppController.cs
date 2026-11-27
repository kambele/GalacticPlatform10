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
	public class AppController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public BSAB_RegulatGen.BSABEntities db { get; set; }   
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
		SignInManager<IdentityUser> SignInManager { get; set; }
		public AppController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager) {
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
            ModuleViewModel model = new ModuleViewModel();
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
            model.Form = null;
            model.AppUser = AppUser;
            model.Module = db.modules.Single(f => f.slug == "apps");
            model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            model.Title = model.Page.name + " - " + model.Module.name;
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);
            model.Db = db;
            return View(model);
        }

        public ActionResult Builder(string id, string tab)
        {
            AppViewModel model = new AppViewModel();
            try
            {
                var index = Guid.Parse(id);

                
                model.Id = id;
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
                var a = db.apps.Single(f => f.id == index);
                var appModel = new AppModel();
                if (a.definition == null || a.definition == "")
                {
                    appModel.Id = a.id.ToString();
                    appModel.Name = a.app_name;
                    appModel.Description = a.description;
                    appModel.appMenus = new List<AppMenu>();
                    appModel.viewTypes = model.ViewTypes;
                    a.definition = JsonConvert.SerializeObject(appModel);
                    db.SaveChanges();
                }
                model.App = a;
                model.AppModel = JsonConvert.DeserializeObject<AppModel>(a.definition);
                var m = db.modules.Single(f => f.slug == "apps");
                model.Module = m;

                model.AppUser = AppUser;
                model.Db = db;
                model.Title = "App Developer - " + model.App.app_name;
                model.ReturnUrl = Url.Action("Builder", "App", new { id = id, tab = tab });
                return View(model);
            }
            catch (Exception ex) {
                return Ok(ex.Message + " - " + ex.StackTrace);
            }
            

            

        }

        public ActionResult MenuDesigner(string id, string key, string tab)
        {


            var index = Guid.Parse(id);

            AppViewModel model = new AppViewModel();
            model.Id = id;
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
            try
            {
                var a = db.apps.Single(f => f.id == index);
                model.App = a;

                var appModel = JsonConvert.DeserializeObject<AppModel>(a.definition);
                if (appModel != null)
                {
                    model.AppModel = appModel;
                    model.AppModel.viewTypes = model.ViewTypes;
                    model.Menu = ThePlatformCore.Utils.Helper.GetMenu(appModel.appMenus, key);
                }


            }
            catch (Exception ex) { }
            try
            {
                var m = db.modules.Single(f => f.slug == "apps");
                model.Module = m;
            }
            catch (Exception ex) { }

            model.AppUser = AppUser;
            model.Db = db;
            model.Title = "App Developer - " + model.App.app_name;
            model.ReturnUrl = Url.Action("Builder", "App", new { id = id, tab = tab });

            return View(model);

        }


        public ActionResult Launch(string id, string key, string dataID, string tab)
        {


            var index = Guid.Parse(id);

            AppViewModel model = new AppViewModel();
            model.Id = id;
            model.dataID = dataID;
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
            if (sessions.ContainsKey("CURRENT_DATA_ID"))
            {
                sessions["CURRENT_DATA_ID"] = dataID;
            }
            else
            {
                sessions.Add("CURRENT_DATA_ID", dataID);
            }
            model.Session = sessions;
            try
            {
                var m = db.modules.Single(f => f.slug == "apps");
                model.Module = m;

                
            }
            catch (Exception ex) { }
            try
            {
                var a = db.apps.Single(f => f.id == index);
                model.App = a;

                var appModel = JsonConvert.DeserializeObject<AppModel>(a.definition);
                if (appModel != null)
                {
                    model.AppModel = appModel;
                    model.AppModel.viewTypes = model.ViewTypes;
                    if (appModel.appMenus != null)
                    {
                        if (appModel.appMenus.Count > 0)
                        {
                            if (key == null)
                            {
                                model.Menu = appModel.appMenus.FirstOrDefault();
                            }
                            else
                            {
                                model.Menu = ThePlatformCore.Utils.Helper.GetMenu(appModel.appMenus, key);
                            }

                           
                        }
                    }

                    

                    
                }
               
                
            }
            catch (Exception ex) { }


            model.AppUser = AppUser;
            model.Db = db;
            model.Title = model.App.app_name;
            model.ReturnUrl = Url.Action("Launch", "App", new { id = id, dataID = dataID, tab = tab });

            return View(model);

        }


        public ActionResult Render(string id, string key, string dataID, string tab)
        {


            var index = Guid.Parse(id);

            AppViewModel model = new AppViewModel();
            model.Id = id;
            model.dataID = dataID;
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
            if (sessions.ContainsKey("CURRENT_DATA_ID"))
            {
                sessions["CURRENT_DATA_ID"] = dataID;
            }
            else
            {
                sessions.Add("CURRENT_DATA_ID", dataID);
            }
            model.Session = sessions;
            try
            {
                var m = db.modules.Single(f => f.slug == "apps");
                model.Module = m;

                
            }
            catch (Exception ex) { }
            try
            {
                var a = db.apps.Single(f => f.id == index);
                model.App = a;

                var appModel = JsonConvert.DeserializeObject<AppModel>(a.definition);
                if (appModel != null)
                {
                    model.AppModel = appModel;
                    model.AppModel.viewTypes = model.ViewTypes;
                    if (appModel.appMenus != null)
                    {
                        if (appModel.appMenus.Count > 0)
                        {
                            if (key == null)
                            {
                                model.Menu = appModel.appMenus.FirstOrDefault();
                            }
                            else
                            {
                                model.Menu = ThePlatformCore.Utils.Helper.GetMenu(appModel.appMenus, key);
                            }


                        }
                    }




                }


            }
            catch (Exception ex) { }


            model.AppUser = AppUser;
            model.Db = db;
            model.Title = model.App.app_name;
            model.ReturnUrl = Url.Action("Launch", "App", new { id = id, dataID = dataID, tab = tab });

            return View(model);

        }
        // GET: ModuleController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ModuleController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            return View();
        }

        // GET: ModuleController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ModuleController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            return View();
        }

        // GET: ModuleController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ModuleController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            return View();
        }
    }
}
