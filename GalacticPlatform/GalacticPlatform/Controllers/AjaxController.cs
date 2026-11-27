using BSAB_RegulatGen;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NPOI.HSSF.Record;
using System.Data;
using System.Diagnostics;
using ThePlatformCore.Models;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
    public class AjaxController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public BSAB_RegulatGen.BSABEntities db { get; set; }

        public AjaxController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        // GET: ActionController
        public ActionResult Index(string name,string actionName, string page, string data, string modalID, string return_url, string prefix, string formID, string module)
        {

            ViewBag.ActionName = actionName;
            ViewBag.Page = page;
            ViewBag.Data = data;
            ViewBag.ModalID = modalID;
            ViewBag.Prefix = prefix;
            ViewBag.FormID = formID;
            ViewBag.Module = module;
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }


            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            ModuleViewModel model = new ModuleViewModel();
            model.SystemDb = new BSABEntities();
            model.Db = db;
            model.ReturnUrl = return_url;
            model.Session = sessions;
            try
            {
                Dictionary<string, string> forms = new Dictionary<string, string>();
                foreach (var s in HttpContext.Request.Form)
                {
                    forms.Add(s.Key, s.Value);

                }
                model.Form = forms;
            }
            catch (Exception ex) { }
            return View(model);
        }
		public ActionResult ModuleRelated(string id, string data, string column, string alias, string return_url, string tab)
		{

			try
			{

				Dictionary<string, object> sessions = new Dictionary<string, object>();
				foreach (var s in HttpContext.Session.Keys)
				{
					sessions.Add(s, HttpContext.Session.GetString(s));

				}
				db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
				var index = Guid.Parse(id);
				var m = db.modules.Single(f => f.id == index);
				ModuleViewModel model = new ModuleViewModel();
				model.SystemDb = new BSABEntities();
				model.Id = id;
				model.Session = sessions;
				model.Module = m;
				model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
				model.Db = db;
				model.Page = model.Module.module_pages.Where(f => f.page_type_id == 4).First();
				model.DataTable = BSAB_RegulatGen.DatabaseHelp.GetAllModuleData(model.Module, " WHERE [" + column + "] = '" + data + "' ", 0, "");
				List<FormValue> hiddens = new List<FormValue>();
				hiddens.Add(new FormValue(column, data));
				List<FormValue> defaults = new List<FormValue>();
				if (model.Module.alias != "")
				{
					var counter = 10000 + model.DataTable.Rows.Count + 1;
					var code = counter.ToString().Substring(1);
					defaults.Add(new FormValue(model.Module.alias, alias + "/" + Helper.GetModuleCode(model.Module) + "/" + code));
				}
				model.Hiddens = hiddens;
				model.Defaults = defaults;
				model.ReturnUrl = return_url;

				return View(model);
			}
			catch (Exception ex)
			{
				return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier, Message = ex.Message, StackTrace = ex.StackTrace });
			}

		}
		public ActionResult DynamicVisual(string id, string return_url, string tab)
		{

			try
			{

				Dictionary<string, object> sessions = new Dictionary<string, object>();
				foreach (var s in HttpContext.Session.Keys)
				{
					sessions.Add(s, HttpContext.Session.GetString(s));

				}
				db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
				var index = Guid.Parse(id);
				WorkspaceViewModel model = new WorkspaceViewModel();
				DataRow row = null;
				DataTable workspaces = Helper.GetQueryDataTable("SELECT * FROM system_workspaces WHERE id = '" + id + "' AND is_deleted = 0 ORDER BY sort_order", Helper.GetDataSessionConnectionString(sessions));
				if (workspaces != null)
				{
					if (workspaces.Rows.Count > 0)
					{
						foreach (DataRow r in workspaces.Rows)
						{
							row = r;
							Workspace ws = new Workspace();
							ws.Id = r["id"].ToString();
							ws.Name = r["name"].ToString();
							ws.Description = r["description"].ToString();
							ws.SortOrder = Convert.ToInt32(r["sort_order"].ToString());
							ws.Icon = r["icon"].ToString();
							ws.Label = r["label"].ToString();
							ws.Color = r["color"].ToString();
							ws.Visibility = r["visibility"].ToString();
							ws.FilterValue = r["display_filters"].ToString();
							if (ws.Visibility == "PRIVATE")
							{
								ws.isPrivate = true;
							}
							else
							{
								ws.isPrivate = false;
							}
							if (ws.Visibility == "PUBLIC")
							{
								ws.isPublic = true;
							}
							else
							{
								ws.isPublic = false;
							}

							if (r["workspace_creator"] != null)
							{
								if (r["workspace_creator"].ToString() != "")
								{
									var uuid = Convert.ToInt32(r["workspace_creator"].ToString());
									var uu = db.users.Single(x => x.id == uuid);
									ws.WorkspaceCreator = uu;
								}
							}

							if (r["workspace_module"] != null)
							{
								if (r["workspace_module"].ToString() != "")
								{
									Guid wm = Guid.Parse(r["workspace_module"].ToString());
									ws.WorkspaceModule = db.modules.Single(x => x.id == wm);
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
							
							model.Workspace = ws;
							model.Workspace.init(sessions);
							try
							{
								var query = Helper.GetWorkspaceQuery(model.Workspace, model.Workspace.Filters, db);
								Helper.SystemLog("GetWorkspaceQuery:Query", query, "Info", sessions);
								model.DataTable = Helper.GetQueryDataTable(query, Helper.GetDataSessionConnectionString(sessions));

								if (model.DataTable != null)
								{
									var table = BuilderHelper.ShowDataTable(db, ws.WorkspaceModule, return_url, sessions, null, model.DataTable, model.DataTable);
									if (table != null)
									{
										var html = "";
										Controls.FilterFormForDataTable(db, ws, ref html, return_url, sessions, null, model.DataTable);
										//Controls.FilterForm2Block(ws.WorkspaceModule)
										ViewBag.FilterControl = html;
										ViewBag.DataTable = table;
									}
								}
							}
							catch (Exception e)
							{

							}

						}
					}
				}
				var wsm = db.modules.Single(f => f.database_table == "system_workspaces");
				if (wsm != null)
				{
					wsm.data_source = Helper.GetDataSessionConnectionString(sessions);
					model.WorkspaceEditPage = wsm.module_pages.First(f => f.page_type_id == 2);
					var hiddens = new List<FormValue>();
					ViewBag.WorkspaceEdit = BuilderHelper.ModalFormHtml(model.WorkspaceEditPage, "Manage Workspace", "EditWorkspace-" + id, model.Form, sessions, "EditWorkspace-" + id, "/Workspace", "Add", "icon-pencil", "btn-default", row, hiddens, null, false, true, true, false, "/PostAjax/", false, false);
				}
				model.ReturnUrl = return_url;



				return View(model);
			}
			catch (Exception ex)
			{
				return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier, Message = ex.Message, StackTrace = ex.StackTrace });
			}

		}
		// GET: ActionController/Details/5

		public ActionResult Workspace(string id, string return_url, string tab)
		{

			try
			{
				
				Dictionary<string, object> sessions = new Dictionary<string, object>();
				foreach (var s in HttpContext.Session.Keys)
				{
					sessions.Add(s, HttpContext.Session.GetString(s));

				}
                db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
                var index = Guid.Parse(id);
                WorkspaceViewModel model = new WorkspaceViewModel();
				DataRow row = null;
				DataTable workspaces = Helper.GetQueryDataTable("SELECT * FROM system_workspaces WHERE id = '"+id+"' AND is_deleted = 0 ORDER BY sort_order", Helper.GetDataSessionConnectionString(sessions));
				if (workspaces != null)
				{
					if (workspaces.Rows.Count > 0)
					{
						foreach (DataRow r in workspaces.Rows)
						{
							row = r;
							Workspace ws = new Workspace();
							ws.Id = r["id"].ToString();
							ws.Name = r["name"].ToString();
							ws.Description = r["description"].ToString();
							ws.SortOrder = Convert.ToInt32(r["sort_order"].ToString());
							ws.Icon = r["icon"].ToString();
							ws.Label = r["label"].ToString();
							ws.Color = r["color"].ToString();
							ws.Visibility = r["visibility"].ToString();
							ws.FilterValue = r["display_filters"].ToString();
							if (ws.Visibility == "PRIVATE")
							{
								ws.isPrivate = true;
							}
							else
							{
								ws.isPrivate = false;
							}
							if (ws.Visibility == "PUBLIC")
							{
								ws.isPublic = true;
							}
							else
							{
								ws.isPublic = false;
							}

							if (r["workspace_creator"] != null)
							{
								if (r["workspace_creator"].ToString() != "")
								{
									var uuid = Convert.ToInt32(r["workspace_creator"].ToString());
									var uu = db.users.Single(x => x.id == uuid);
									ws.WorkspaceCreator = uu;
								}
							}

							if (r["workspace_module"] != null)
							{
								if (r["workspace_module"].ToString() != "")
								{
									Guid wm = Guid.Parse(r["workspace_module"].ToString());
									ws.WorkspaceModule = db.modules.Single(x => x.id == wm);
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
							model.Workspace = ws;
							model.Workspace.init(sessions);
							try
							{
								var query = Helper.GetWorkspaceQuery(model.Workspace, model.Workspace.Filters, db);
								Helper.SystemLog("GetWorkspaceQuery:Query", query, "Info", sessions);
								model.DataTable = Helper.GetQueryDataTable(query, Helper.GetDataSessionConnectionString(sessions));

								if (model.DataTable != null)
								{
									var table = BuilderHelper.ShowDataTable(db, ws.WorkspaceModule, return_url, sessions, null, model.DataTable, model.DataTable);
									if (table != null)
									{
										var html = "";
										Controls.FilterFormForDataTable(db, ws, ref html, return_url, sessions, null, model.DataTable);
										//Controls.FilterForm2Block(ws.WorkspaceModule)
											ViewBag.FilterControl = html;
										ViewBag.DataTable = table;
									}
								}
							}
							catch (Exception e)
							{

							}
							
						}
					}
				}
				var wsm = db.modules.Single(f => f.database_table == "system_workspaces");
				if (wsm != null)
				{
					wsm.data_source = Helper.GetDataSessionConnectionString(sessions);
					model.WorkspaceEditPage = wsm.module_pages.First(f => f.page_type_id == 2);
					var hiddens = new List<FormValue>();
					ViewBag.WorkspaceEdit = BuilderHelper.ModalFormHtml(model.WorkspaceEditPage, "Manage Workspace", "EditWorkspace-" + id, model.Form, sessions, "EditWorkspace-" + id, "/Workspace", "Add", "icon-pencil", "btn-default", row, hiddens, null, false, true, true, false, "/PostAjax/", false, false);
				}
				model.ReturnUrl = return_url;

				

				return View(model);
			}
			catch (Exception ex)
			{
				return View("Error",new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier, Message = ex.Message, StackTrace = ex.StackTrace });
			}

		}
		// GET: ActionController/Details/5
		public ActionResult BuilderItems(string id, string tab)
        {
            
            try
            {
                
                Dictionary<string, object> sessions = new Dictionary<string, object>();
                foreach (var s in HttpContext.Session.Keys)
                {
                    sessions.Add(s, HttpContext.Session.GetString(s));

                }
                db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
               
                var index = Guid.Parse(id);
                var m = db.modules.Single(f => f.id == index);
                ModuleViewModel model = new ModuleViewModel();
                model.SystemDb = new BSABEntities();
                model.Id = id;
                model.Session = sessions;
                model.Module = m;
                model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
                model.Db = db;
                model.ReturnUrl = Url.Action("Developer", "Module", new { id = id, tab = tab });
                
                return View(model);
            }
            catch (Exception ex) {
                return  View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
           
        }
		public ActionResult BuilderPermissions(string id, string tab)
		{

			try
			{

				Dictionary<string, object> sessions = new Dictionary<string, object>();
				foreach (var s in HttpContext.Session.Keys)
				{
					sessions.Add(s, HttpContext.Session.GetString(s));

				}
				db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));

				var index = Guid.Parse(id);
				var m = db.modules.Single(f => f.slug == "module_permissions");
                
				ModuleViewModel model = new ModuleViewModel();
				model.SystemDb = new BSABEntities();
				model.Id = id;
				model.Session = sessions;
				model.Module = m;
				model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
				model.Db = db;
                model.Page = m.module_pages.First(f => f.page_type_id == 5);
                model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, " [module] = '" + id + "'", model.Session);
				model.ReturnUrl = Url.Action("Developer", "Module", new { id = id, tab = tab });

				return View(model);
			}
			catch (Exception ex)
			{
                return Ok(ex.Message + " <br/>" + ex.StackTrace);
			}

		}
		public async Task<JsonResult> AutoComplete(string table, string columnName, string q)
        {

            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
           
            q = q.ToUpper();

            var query = "SELECT " + columnName + " FROM " + table + " WHERE UPPER(" + columnName + ") LIKE '%" + q + "%' ";
            query = query + " ORDER BY " + columnName + "  ";
            var dt = Helper.GetQueryDataTable(query.Replace("[QUERY]", ""), Helper.GetDataSessionConnectionString(sessions));

			var list = new List<string>();

			foreach (var r in (from rr in dt.AsEnumerable() select rr[columnName]).Distinct())
			{
				list.Add(r.ToString());
			}

			return Json(list);




		}


        public ActionResult BuilderPage(string id, string tab)
        {

            try
            {
               
                Dictionary<string, object> sessions = new Dictionary<string, object>();
                foreach (var s in HttpContext.Session.Keys)
                {
                    sessions.Add(s, HttpContext.Session.GetString(s));

                }
                db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
                
                var index = Guid.Parse(id);
                var p = db.module_pages.Single(f => f.id == index);
                ModuleViewModel model = new ModuleViewModel();
                model.SystemDb = new BSABEntities();
                model.Id = id;
                model.Session = sessions;
                model.Module = p.module;
                model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);

                model.Db = db;
                //model.ReturnUrl = Url.Action("Developer", "Module", new { id = id, tab = tab });
                model.ReturnUrl = "/Module/Developer?id=" + p.module.id.ToString();

                return View(model);
            }
            catch (Exception ex)
            {
                return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }

        }


    }
}
public class LookupObject
{
    public string value { get; set; }
    public string text { get; set; }
}