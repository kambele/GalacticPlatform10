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
    public partial class WorkflowController : Controller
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
        public async Task<IActionResult> Builder(string? id, string? tab, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(id))
                return await OpenBuilderWorkspace(id, tab, cancellationToken);

            WorkflowViewModel model = new WorkflowViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Workflow/Builder");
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
            model.ReturnUrl = Url.Action("Builder", "Workflow");
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);

            model.platformSystems = BSAB_RegulatGen.Helper.GetPlatformSystem();
            var createWorkflow = model.Module.module_pages.First(f => f.page_type_id == 1);
            createWorkflow.name = "Workflow";
			ViewBag.AddProcessDefinition = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(createWorkflow, "Create New Workflow", "AddProcessDef", model.Form, model.Session, "AddProcessDef", model.ReturnUrl, "Create New Process Definition", "icon-add", "btn btn-primary", null, null, null, true, false, true, true, "/PostAjax/",true, true);

            return View(model);

        }


    }
}
