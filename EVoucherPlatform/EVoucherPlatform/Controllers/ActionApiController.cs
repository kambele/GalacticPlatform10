using BSAB_RegulatGen;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Newtonsoft.Json;
using System.Data;
using System.Text.Json;
using ThePlatformCore.Models;
using ThePlatformCore.Utils;
using ThePlatformCore.ViewModel;
using Helper = ThePlatformCore.Utils.Helper;
using ResponseAPI = ThePlatformCore.Models.ResponseAPI;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ThePlatformCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActionApiController : ControllerBase
    {
        public BSABEntities db { get; set; }
        private readonly ILogger<HomeController> _logger;
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }

        public ActionApiController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager) { 
            db = new BSABEntities();
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager;
            var User = SignInManager.Context.User;

            
        }

        [HttpPost]
        public IActionResult Post([FromBody] JsonElement value)
        {
            ResponseAPI resp = new ResponseAPI();
            try
            {
                Dictionary<string, string> values1 = new Dictionary<string, string>();
                string ActionName = "";
                string dataID = "";
                string prefix = "";
                foreach (var i in value.EnumerateObject())
                {
                    values1.Add(i.Name, i.Value.ToString());

                    if (i.Name == "actionName")
                    {
                        ActionName = i.Value.ToString();
                    }
                    if (i.Name == "dataID")
                    {
                        dataID = i.Value.ToString();
                    }
                    if (i.Name == "prefix")
                    {
                        prefix = i.Value.ToString();
                    }
                }
                Dictionary<string, object> sessions = new Dictionary<string, object>();
                foreach (var s in HttpContext.Session.Keys)
                {
                    sessions.Add(s, HttpContext.Session.GetString(s));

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
                if (sessions.ContainsKey("CURRENT_DATA_ID"))
                {
                    sessions["CURRENT_DATA_ID"] = dataID;
                }
                else
                {
                    sessions.Add("CURRENT_DATA_ID", dataID);
                }

                bool okay = false;

                if (ActionName == "AddAppMenu") {
                    okay = true;
                    try
                    {
                        var appID = Guid.Parse(dataID);
                        var app = db.apps.Single(f => f.id == appID);

                        AppModel appModel = null;
                        if (app.definition == null || app.definition == "") {
                            appModel = new AppModel();
                            appModel.Id = app.id.ToString();
                            appModel.Name = app.app_name;
                            appModel.appMenus = new List<AppMenu>();
                        } else
                        {
                            appModel = JsonConvert.DeserializeObject<AppModel>(app.definition);
                        }

                        if (appModel != null) {
                            appModel.init();
                            AppMenu menu = new AppMenu();
                            menu.Key = Guid.NewGuid().ToString();   
                            menu.Title = values1["Name"];
                            AppMenuDefinition md = new AppMenuDefinition();
                            md.Name = values1["Name"];
                            md.Sort_Order = Convert.ToInt32(values1["Sort_Order"]);
                            md.ViewType = values1["ViewType"];
                            menu.AppMenuDefinition = md;
                            menu.Children = new List<AppMenu>();

                            if (values1.ContainsKey("MenuKey"))
                            {
                                if (values1["MenuKey"] == "")
                                {
                                    appModel.appMenus.Add(menu);
                                }
                                else
                                {
                                    Helper.AssignSubMenuToMenu(appModel.appMenus, menu, values1["MenuKey"]);
                                }
                                
                            }
                            
                            app.definition = JsonConvert.SerializeObject(appModel);
                        }


                        db.SaveChanges();

                        resp.message = "App Menu Created";
                        resp.status = "success";
                        resp.data = appModel;
                    }
                    catch(Exception ex) {

                        resp.message = "App Menu Not Created: " + ex.Message;
                        resp.status = "failed";
                        resp.data = ex.StackTrace;
                    }
                   

                }

                if (ActionName == "BuildApp")
                {
                    okay = true;
                    try
                    {
                        var appID = Guid.Parse(dataID);
                        var a = db.apps.Single(f => f.id == appID);
                        if (a.definition == null || a.definition == "")
                        {
                            var appModel = new AppModel();
                            var model = new AppViewModel();
                            appModel.Id = a.id.ToString();
                            appModel.Name = a.app_name;
                            appModel.Description = a.description;
                            appModel.appMenus = new List<AppMenu>();
                            appModel.viewTypes = model.ViewTypes;
                            a.definition = JsonConvert.SerializeObject(appModel);
                            db.SaveChanges();
                            resp.message = "App Created";
                            resp.status = "success";
                            resp.data = appModel;
                        }
                        else
                        {
                            resp.message = "App Already Created";
                            resp.status = "success";
                            resp.data = a;
                        }
                        

                        
                    }
                    catch (Exception ex)
                    {

                        resp.message = "App Menu Not Created: " + ex.Message;
                        resp.status = "failed";
                        resp.data = ex.StackTrace;
                    }


                }

                if (ActionName == "EditAppMenu")
                {
                    okay = true;
                    try
                    {
                        var appID = Guid.Parse(dataID);
                        var app = db.apps.Single(f => f.id == appID);

                        AppModel appModel = appModel = JsonConvert.DeserializeObject<AppModel>(app.definition);
                        AppViewModel model = new AppViewModel();    
                        if (appModel != null)
                        {

                            var menu = new AppMenu();
                            menu.Title = values1["Name"];
                            menu.Key = values1["MenuKey"];
                            menu.AppMenuDefinition = new AppMenuDefinition();
                            menu.AppMenuDefinition.Name = values1["Name"];
                            menu.AppMenuDefinition.Sort_Order = Convert.ToInt32(values1["Sort_Order"]);
                            menu.AppMenuDefinition.IsDebug = Convert.ToBoolean(values1["IsDebug"]);
                            menu.AppMenuDefinition.ViewType = values1["ViewType"];

                            foreach (var vt in model.ViewTypes)
                            {
                                if (vt.Name == menu.AppMenuDefinition.ViewType)
                                {
                                    foreach (var p in vt.Properties)
                                    {
                                        if (menu.AppMenuDefinition.appViewProperties.ContainsKey(p.Name))
                                        {
                                            menu.AppMenuDefinition.appViewProperties[p.Name] = values1[p.Name];
                                        }
                                        else
                                        {
                                            if (values1.ContainsKey(p.Name))
                                            {
                                                menu.AppMenuDefinition.appViewProperties.Add(p.Name, values1[p.Name]);
                                            }
                                            else
                                            {
                                                menu.AppMenuDefinition.appViewProperties.Add(p.Name, null);
                                            }
                                            
                                        }
                                    }
                                }
                            }
                            appModel.viewTypes = model.ViewTypes;
                            Helper.UpdateMenu(appModel.appMenus, menu, menu.Key, ref appModel, values1);

                            app.definition = JsonConvert.SerializeObject(appModel);
                        }


                        db.SaveChanges();

                        resp.message = "App Menu Update";
                        resp.status = "success";
                        resp.data = appModel;
                    }
                    catch (Exception ex)
                    {

                        resp.message = "App Menu Not Update: " + ex.Message;
                        resp.status = "failed";
                        resp.data = ex.StackTrace;
                    }


                }

                if (ActionName == "DeleteAppMenu")
                {
                    okay = true;
                    try
                    {
                        var appID = Guid.Parse(dataID);
                        var app = db.apps.Single(f => f.id == appID);

                        AppModel appModel = appModel = JsonConvert.DeserializeObject<AppModel>(app.definition);
                        AppViewModel model = new AppViewModel();
                        if (appModel != null) { 
                        
                            Helper.RemoveMenu(appModel.appMenus, values1["MenuKey"]);
                            app.definition = JsonConvert.SerializeObject(appModel);
                        }


                        db.SaveChanges();

                        resp.message = "App Menu Update";
                        resp.status = "success";
                        resp.data = appModel;
                    }
                    catch (Exception ex)
                    {

                        resp.message = "App Menu Not Created: " + ex.Message;
                        resp.status = "failed";
                        resp.data = ex.StackTrace;
                    }


                }


                if (ActionName == "CreateForm")
                {
                    var formID = Guid.Parse(dataID);
                    var form = db.forms.Single(f => f.id == formID);

                   

                   var msg = BSAB_RegulatGen.Helper.CreateForm(db, form.name, "", values1["entity"], "", form.id.ToString(), DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"), sessions);

                    okay = true;

                    resp.message = "Create Form";
                    resp.status = "success";
                    resp.data = msg;
                }
                if (ActionName == "ClearFormSetSection")
                {

                    var mpid = Guid.Parse(values1["module_page_id"]);
                    var dataid = Convert.ToInt32(values1["data_id"]);

                    var mp = db.module_pages.Single(f => f.id == mpid);
                    var dick = new Dictionary<string, string>();
                    foreach(var i in mp.module_page_items.Where(f => f.is_show == true))
                    {
                        dick.Add(i.module_items.database_column, "");
                    }
                    resp.data =BSAB_RegulatGen.Helper.UpdateModulePageDataPost(mp, values1["data_id"], "", dick, null);
                    okay = true;

                    resp.message = "ClearFormSetSection";
                    resp.status = "success";
                   
                }

                if (ActionName == "SubmitForm")
                {

                    var dataid = Convert.ToInt32(values1["dataID"]);
                    var dick = new Dictionary<string, string>();
                    
                    var formSubmissionVersion = db.form_submission_versions.Single(f => f.id == dataid);
                    formSubmissionVersion.status = 4;
                    formSubmissionVersion.submitted_by = AppUser.id;
                    formSubmissionVersion.submitted_on = DateTime.Now;
                    formSubmissionVersion.last_state_changed_by = AppUser.id;
                    formSubmissionVersion.last_state_changed_on = DateTime.Now;
                    db.SaveChanges();

                    var formSubmission = db.form_submissions.Single(f => f.id == formSubmissionVersion.form_submission);
                    formSubmission.status = 4;
                    

                    db.SaveChanges();


                    okay = true;

                    resp.message = ActionName;
                    resp.status = "success";

                }



                if (okay)
                {
                    return Ok(resp);
                }
                else
                {
                    resp.status = "failed";
                    resp.message = "No Action Specified";
                    resp.data = value;
                    return BadRequest(resp);
                }

            }
            catch (Exception ex)
            {
                resp.message = ex.Message;
                resp.data = ex.StackTrace;
                resp.status = "failed";
                return BadRequest(ex.Message);
            }
            



        }
        [HttpGet("{id}")]
        public IActionResult Index(string id, string name)
        {
            ResponseAPI res = new ResponseAPI();

            if (name == "GetAppMenu")
            {
                try
                {
                    //var i = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(id));
                    var appID = Guid.Parse(id);
                    var app = db.apps.Single(f => f.id == appID);

                    if (app.definition != null || app.definition != "")
                    {
                        var appModel = JsonConvert.DeserializeObject<AppModel>(app.definition);
                       
                        if (appModel != null)
                        {
                            Helper.ExpandMenu(appModel.appMenus);
                            return Ok(appModel.appMenus);
                        }
                        else
                        {
                            return BadRequest("No app definition");
                        }
                    }
                    else
                    {
                        return BadRequest("No app definition");
                    }


                }
                catch (Exception ex)
                {
                    res.status = "failed";
                    res.data = ex.StackTrace;
                    res.message = ex.Message + ": " + id;
                    return BadRequest(res);
                }
            }
            else
            {
                return BadRequest("No Action specified");
            }

            
        }


    }
}
