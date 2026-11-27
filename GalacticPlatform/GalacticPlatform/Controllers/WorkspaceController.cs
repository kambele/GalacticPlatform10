using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ThePlatformCore.Models;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ThePlatformCore.ViewModel;
using System.Data;
using NPOI.HSSF.Record;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public class WorkspaceController : Controller
	{
		private readonly ILogger<WorkspaceController> _logger;
		public BSABEntities db { get; set; }
		public BSAB_RegulatGen.user AppUser { get; set; }
		public UserManager<IdentityUser> userManager { get; set; }
		SignInManager<IdentityUser> SignInManager { get; set; }

		public WorkspaceController(ILogger<WorkspaceController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager)
		{
			_logger = logger;
			userManager = _userManager;
			SignInManager = _SignInManager;

		}


		public IActionResult Index()
		{
			WorkspaceViewModel model = new WorkspaceViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			if (!sessions.ContainsKey("ConnectionString"))
			{
				return Redirect("/identity/Account/Login?ReturnUrl=/Workspace");
			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			model.SystemDb = new BSABEntities();
			var User = SignInManager.Context.User;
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
			}

			model.Session = sessions;
			model.Form = null;
			model.AppUser = AppUser;
			model.ReturnUrl = "/Workspace";
			model.Title =  AppUser.first_name + " Workspace";
			model.Db = db;
			model.Id = HttpContext.Session.GetInt32("CURRENT_USER_ID").ToString();

			model.Workspaces = new List<Workspace>();
			DataTable workspaces = Helper.GetQueryDataTable("SELECT * FROM system_workspaces WHERE is_deleted = 0 ORDER BY sort_order", Helper.GetDataSessionConnectionString(sessions));
			if (workspaces != null)
			{
				if (workspaces.Rows.Count > 0)
				{
					foreach (DataRow r in workspaces.Rows )
					{

						Workspace ws = new Workspace();
						ws.Id = r["id"].ToString();
						ws.Name = r["name"].ToString();
						ws.Description = r["description"].ToString();
						ws.SortOrder = Convert.ToInt32(r["sort_order"].ToString());
						ws.Icon = r["icon"].ToString();
						ws.Label = r["label"].ToString();
						ws.Color = r["color"].ToString();
						ws.FilterValue = r["display_filters"].ToString();
						ws.Visibility = r["visibility"].ToString();
						if(ws.Visibility == "PRIVATE")
						{
							ws.isPrivate = true;
						}
						else
						{
							ws.isPrivate= false;
						}
						if (ws.Visibility == "PUBLIC")
						{
							ws.isPublic = true;
						}
						else
						{
							ws.isPublic = false;
						}

						if (r["workspace_module"] != null)
						{
							if (r["workspace_module"].ToString() != "")
							{
								Guid wm = Guid.Parse(r["workspace_module"].ToString());
								ws.WorkspaceModule = db.modules.Single( x => x.id == wm );
							}
						}
						if (r["granted_users"] != null)
						{
							if (r["granted_users"].ToString() != "")
							{
								ws.GrantedUsers = new List<user>();
								foreach (var u in r["granted_users"].ToString().Split(","))
								{
									var uuid = Convert.ToInt32(u.Trim());
									var uu = db.users.Single(x => x.id == uuid);
									ws.GrantedUsers.Add(uu);
								}
							}
						}
						if (r["granted_role"] != null)
						{
							if (r["granted_role"].ToString() != "")
							{
								ws.GrantedRole = new List<int>();
								foreach (var u in r["granted_role"].ToString().Split(","))
								{
									var rid = Convert.ToInt32(u.Trim());
									ws.GrantedRole.Add(rid);
								}
							}
						}
						if (r["date_range_item"] != null)
						{
							try
							{
								ws.DateRangeItem = Guid.Parse(r["date_range_item"].ToString());
								try
								{
									ws.DateRangeModuleItem = db.module_items.Single(f => f.id == ws.DateRangeItem);
								}
								catch (Exception ex)
								{
								}
								if (r["date_range_interval_type"] != null)
								{
									ws.DateRangeIntervalType = r["date_range_interval_type"].ToString();

								}
								if (r["date_range_interval"] != null)
								{
									ws.DateRangeInterval = Convert.ToInt32(r["date_range_interval"].ToString());

								}
							}
							catch (Exception ex)
							{

							}
							
						}
						ws.init(sessions);
						model.Workspaces.Add(ws);
					}
				}
			}

			var wsm = db.modules.Single(f => f.database_table == "system_workspaces");
			if (wsm != null)
			{
				wsm.data_source = Helper.GetDataSessionConnectionString(sessions);
				model.WorkspaceAddPage = wsm.module_pages.First(f => f.page_type_id == 1);
				var hiddens = new List<FormValue>();
				hiddens.Add(new FormValue("workspace_creator", AppUser.id.ToString()));
				ViewBag.WorkspaceAdd = BuilderHelper.ModalFormHtml(model.WorkspaceAddPage, "Create a Workspace", "AddWorkspace", model.Form, model.Session, "AddWorkspace", "/Workspace", "Add", "icon-add", "btn-default", null, hiddens, null, false, true, true, false, "/PostAjax/", false, false);
			}

			return View(model);

			//return Redirect("/LandingPage");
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