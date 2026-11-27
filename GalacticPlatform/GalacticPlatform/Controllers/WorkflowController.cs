using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic;
using NPOI.HSSF.Model;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using ThePlatformCore.Models;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
    [Authorize]
    public class WorkflowController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _hostEnvironment;
        public BSAB_RegulatGen.BSABEntities db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }
        public WorkflowController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager, IWebHostEnvironment environment)
        {
            _logger = logger;
            _hostEnvironment = environment;
            userManager = _userManager;
            SignInManager = _SignInManager;
            var User = SignInManager.Context.User;

        }
        // GET: ModuleController
        public ActionResult Index()
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Workflow/");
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
            //Dictionary<string, string> forms = new Dictionary<string, string>();
            //foreach (var s in HttpContext.Request.Form)
            //{
            //    forms.Add(s.Key, s.Value);


            //}
            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
            model.Module = db.modules.Single(f => f.slug == "processes");
            model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            model.Title = "Workflow - All";
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            
            return View(model);
        }

        public ActionResult My()
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Workflow/");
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
            //Dictionary<string, string> forms = new Dictionary<string, string>();
            //foreach (var s in HttpContext.Request.Form)
            //{
            //    forms.Add(s.Key, s.Value);


            //}
            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
            model.Module = db.modules.Single(f => f.slug == "processes");
            model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            var username = "";
            if (AppUser.first_name !=null && AppUser.last_name != null)
            {
                username = AppUser.first_name + " " + AppUser.last_name;
            }
            else
            {
                username = AppUser.username;
            }
                model.Title = "My Workflow - " + username;
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "assigned_to = '"+AppUser.id.ToString() +"' ", sessions);
            return View(model);
        }

        public ActionResult Builder(string id, string tab)
        {
            WorkflowViewModel model = new WorkflowViewModel();
            model.Id = id;
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                if (id != null)
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Workflow/Builder/?id=" + id);
                }
                else
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Workflow/Builder");
                }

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
            model.Session = sessions;

            var m = db.modules.Single(f => f.slug == "process_definitions");
            model.Module = m;
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);

            model.AppUser = AppUser;
            model.Db = db;
            //model.Title = "Module Developer - " + model.Module.name;
            model.ReturnUrl = Url.Action("Builder", "Workflow", new { id = id, tab = tab });
            if (id == null)
            {
                model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);
            }
            else
            {
                var index = Guid.Parse(id);
                var rows = DatabaseHelp.GetModuleDataWhereHtml(model.Module, " id = '" + id + "'", sessions).Rows;
                var r = rows[0];
                model.DataRow = r;
                ViewBag.EditProcessDef = BuilderHelper.Form3html(model.Module.module_pages.First(f => f.page_type_id == 2), "Edit-" + r["id"].ToString(), model.ReturnUrl, null, model.Session, r, null, null, false, null, null, false, false, "/PostAjax/", "Edit-" + r["id"].ToString, true, false, false,true,2);
                //ViewBag.AddTaskDef = BuilderHelper.Form2html(model.Db.modules.Single(f => f.slug == "task_definitions").module_pages.First(f => f.page_type_id == 1), "Add-" + r["id"].ToString(), model.ReturnUrl, null, model.Session, r, null, null, false, null, null, false, true, "/PostAjax/", "Add-" + r["id"].ToString, true, false, false);
                List<FormValue> hiddens = new List<FormValue>();
                hiddens.Add(new FormValue("process_definition", r["id"].ToString()));
                ViewBag.AddTaskDef = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(model.Db.modules.Single(f => f.slug == "task_definitions").module_pages.First(f => f.page_type_id == 1), "Create New Task Definition", "AddProcessDef", model.Form, model.Session, "AddTaskDef", model.ReturnUrl, "Create New Task Definition", "icon-add", "d-flex align-items-center text-body", null, hiddens, null, true, false, true, true,"/PostAjax/",true, true, 1,"lg",false);
                ViewBag.EditWorkflowDef = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(model.Module.module_pages.First(f => f.page_type_id == 2), "Edit Workflow: " + model.DataRow[m.alias].ToString(), "EditProcessDef", model.Form, model.Session, "EditProcessDef", model.ReturnUrl, "Edit", "icon-pencil", "d-flex align-items-center text-body", model.DataRow, hiddens, null, false, false, true, true,"/PostAjax/",true, true, 1,"lg",false);


                if (r != null)
                {
                    if (r["module"] != null)
                    {
                        var wmid = Guid.Parse(r["module"].ToString());
                        model.WorkflowModule = db.modules.Single(f => f.id == wmid);
                    }
                }
            
            
            }


            model.platformSystems = BSAB_RegulatGen.Helper.GetPlatformSystem();
            var createWorkflow = model.Module.module_pages.First(f => f.page_type_id == 1);
            createWorkflow.name = "Workflow";
			ViewBag.AddProcessDefinition = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(createWorkflow, "Create New Workflow", "AddProcessDef", model.Form, model.Session, "AddProcessDef", model.ReturnUrl, "Create New Process Definition", "icon-add", "btn btn-primary", null, null, null, true, false, true, true, "/PostAjax/",true, true);

            return View(model);

        }


        public ActionResult Workboard(string id, string tab)
        {
            WorkflowViewModel model = new WorkflowViewModel();
            model.Id = id;
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                if (id != null)
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Workflow/Workboard/?id=" + id);
                }
                else
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Workflow/");
                }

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
            model.Session = sessions;

            var m = db.modules.Single(f => f.slug == "processes");
            model.Module = m;
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);

            model.AppUser = AppUser;
            model.Db = db;
            //model.Title = "Module Developer - " + model.Module.name;
            model.ReturnUrl = Url.Action("Workboard", "Workflow", new { id = id, tab = tab });
            if (id == null)
            {
                model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);
            }
            else
            {
                var index = id;
                var pdm = db.modules.Single(f => f.slug == "process_definitions");
                var ps = db.modules.Single(f => f.slug == "process_status");
                pdm.data_source = Helper.GetDataSessionConnectionString(sessions);
                ps.data_source = Helper.GetDataSessionConnectionString(sessions);
                var rows = DatabaseHelp.GetModuleDataWhereHtml(model.Module, " id = '" + id + "'", sessions).Rows;
                
                var r = rows[0];
                var pdrows = DatabaseHelp.GetModuleDataWhereHtml(pdm, " id = '" + r["process_definition"].ToString() + "'" ,sessions ).Rows;
                var pdr = pdrows[0];
                var psrows = DatabaseHelp.GetModuleDataWhereHtml(ps, " id = '" + r["status"].ToString() + "'", sessions).Rows;
                var psr = psrows[0];
                model.DataRow = r;
                ViewBag.Status = psr["name"].ToString();
                ViewBag.EditProcessDef = BuilderHelper.Form2html(model.Module.module_pages.First(f => f.page_type_id == 2), "Edit-" + r["id"].ToString(), model.ReturnUrl, null, model.Session, r, null, null, false, null, null, false, false, "/PostAjax/", "Edit-" + r["id"].ToString, true, false, false);
                //ViewBag.AddTaskDef = BuilderHelper.Form2html(model.Db.modules.Single(f => f.slug == "task_definitions").module_pages.First(f => f.page_type_id == 1), "Add-" + r["id"].ToString(), model.ReturnUrl, null, model.Session, r, null, null, false, null, null, false, true, "/PostAjax/", "Add-" + r["id"].ToString, true, false, false);
                List<FormValue> hiddens = new List<FormValue>();
                //hiddens.Add(new FormValue("process_definition", r["id"].ToString()));
                //ViewBag.AddTaskDef = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(model.Db.modules.Single(f => f.slug == "task_definitions").module_pages.First(f => f.page_type_id == 1), "Create New Task Definition", "AddProcessDef", model.Form, model.Session, "AddTaskDef", model.ReturnUrl, "Create New Task Definition", "icon-add", "d-flex align-items-center text-body", null, hiddens, null, true, false, true, true);


                if (pdr != null)
                {
                    if (pdr["module"] != null)
                    {
                        var wmid = Guid.Parse(pdr["module"].ToString());
                        model.WorkflowModule = db.modules.Single(f => f.id == wmid);
                    }
                }


            }


            model.platformSystems = BSAB_RegulatGen.Helper.GetPlatformSystem();

            //ViewBag.AddProcessDefinition = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(model.Module.module_pages.First(f => f.page_type_id == 1), "Create New Workflow", "AddProcessDef", model.Form, model.Session, "AddProcessDef", model.ReturnUrl, "Create New Process Definition", "icon-add", "btn btn-primary", null, null, null, true, false, true, true);

            return View(model);

        }



    }
}
