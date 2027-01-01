using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Functions;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;
using PdfSharpCore.Utils;
using System;
using System.Buffers.Text;
using System.Security.Cryptography;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public partial class ActionController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _hostEnvironment;
        public BSAB_RegulatGen.BSABEntities db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }
        public BSAB_RegulatGen.entity Entity { get; set; }

        public ActionController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager, IWebHostEnvironment environment)
        {
            _logger = logger;
            _hostEnvironment = environment;
            userManager = _userManager;
            SignInManager = _SignInManager;
            

            //AppUser = db.users.Single(f => f.username == User.Identity.Name);






        }
        // GET: ActionController
        public async Task<IActionResult> Index(string name,string actionName, string page, string data, string modalID, string return_url, string prefix, string formID, string module,string param, string autoCols, string hiddens, string silentSave, string silentAdd, string slug, string colSize, string isReadyOnly, CancellationToken cancellationToken)
        {
            if (string.Equals(actionName, "load-module-files", StringComparison.OrdinalIgnoreCase))
                return await ModuleFiles(page, data, param, cancellationToken);

            ViewBag.ActionName = actionName;
            ViewBag.Page = page;
            ViewBag.Data = data;
            ViewBag.ModalID = modalID;
            ViewBag.ReturnUrl = return_url;
            ViewBag.Prefix = prefix;
            ViewBag.FormID = formID;
            ViewBag.Param = param;
            ViewBag.Module = module;
            ViewBag.AutoCols = autoCols;
            ViewBag.Hiddens = hiddens;
            ViewBag.SilentSave = silentSave;
            ViewBag.SilentAdd = silentAdd;
            ViewBag.Slug = slug;
            ViewBag.colSize = colSize;
            ViewBag.isReadyOnly = isReadyOnly;

            var excludes = new List<string>();
            excludes.Add("modules");
            excludes.Add("module_items");
            excludes.Add("module_page_items");
            excludes.Add("module_pages");




            ModuleViewModel model = new ModuleViewModel();
            model.Excludes = excludes;
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
            AppUser = db.users.Single(f => f.username == User.Identity.Name);
            model.AppUser = AppUser;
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                }
            }
            try
            {
                Dictionary<string, string> forms = new Dictionary<string, string>();
                foreach (var s in HttpContext.Request.Form)
                {
                    forms.Add(s.Key, s.Value.ToString());

                }
                model.Form = forms;
            }
            catch (Exception ex) { }
            model.Db = db;
            model.ReturnUrl = return_url;
            model.Session = sessions;

            if (actionName == "get-workflow")
            {
                Response.Headers.CacheControl = "no-store";
                if (!long.TryParse(data, out var workItemId) || workItemId <= 0) return BadRequest();
                var processPage = WorkflowQueueData.ProcessPage(db, sessions);
                if (processPage == null) return Forbid();
                var process = await ModuleSearchRows.Find(new ModuleViewModel { Module = processPage.module, Page = processPage, Session = sessions },
                    workItemId.ToString(System.Globalization.CultureInfo.InvariantCulture), null, cancellationToken);
                if (process == null) return NotFound();
                ViewBag.WorkflowProcess = process;
                if (!Url.IsLocalUrl(return_url)) model.ReturnUrl = Url.Action("Workboard", "Workflow", new { id = workItemId });
            }
            

            if (actionName == "deploy-module")
            {
                var id = Guid.Parse(param);
                Helper.DeployModule(id, sessions);
                return Redirect(return_url);
            }
			
			else if (actionName == "auto-sort-module-item")
            {
                Helper.AutoSortModuleItems(param, db);
                return Redirect(return_url);
            }
            else if (actionName == "clear-logs")
            {
                Helper.ExecuteQuery("DELETE FROM system_logs", Helper.GetDataSessionConnectionString(sessions));
                return Redirect(return_url);
            }
            else if (actionName == "remove-image")
            {
                Helper.RemoveImage(Guid.Parse(param), Convert.ToInt32(data), db, sessions);
                return Redirect(return_url);
            }
			else if (actionName == "edit-workspace-filter")
			{
				try
				{
					Guid postedWorkspaceId = Guid.Empty;

					if (!string.IsNullOrWhiteSpace(HttpContext.Request.Form["WorkspaceId"]))
					{
						Guid.TryParse(HttpContext.Request.Form["WorkspaceId"], out postedWorkspaceId);
					}

					var items = new List<WorkspaceFilterPostItem>();

					foreach (var formKey in HttpContext.Request.Form.Keys)
					{
						var key = formKey?.ToString();
						if (string.IsNullOrWhiteSpace(key)) continue;
						if (!key.StartsWith("SelectedFieldId-")) continue;

						var suffix = key.Substring("SelectedFieldId-".Length);

						var fieldValue = HttpContext.Request.Form[key].ToString();
						if (string.IsNullOrWhiteSpace(fieldValue)) continue;

						Guid moduleItemId = Guid.Empty;
						Guid.TryParse(fieldValue, out moduleItemId);

						var moduleKey = "SelectedModuleId-" + suffix;
						var prefixKey = "SelectedPrefix-" + suffix;
						var isMainKey = "SelectedIsMain-" + suffix;
						var orderKey = "SelectedOrder-" + suffix;

						Guid moduleId = Guid.Empty;
						if (!string.IsNullOrWhiteSpace(HttpContext.Request.Form[moduleKey]))
						{
							Guid.TryParse(HttpContext.Request.Form[moduleKey], out moduleId);
						}

						string prefixx = HttpContext.Request.Form[prefixKey].ToString();

						bool isMain = false;
						if (!string.IsNullOrWhiteSpace(HttpContext.Request.Form[isMainKey]))
						{
							isMain = HttpContext.Request.Form[isMainKey].ToString() == "1";
						}

						int sortOrder = 0;
						if (!string.IsNullOrWhiteSpace(HttpContext.Request.Form[orderKey]))
						{
							int.TryParse(HttpContext.Request.Form[orderKey], out sortOrder);
						}

						Guid? foreignItemId = null;
						if (!string.IsNullOrWhiteSpace(prefixx) && Guid.TryParse(prefixx, out Guid parsedForeignId))
						{
							foreignItemId = parsedForeignId;
						}

						if (postedWorkspaceId == Guid.Empty || moduleId == Guid.Empty || moduleItemId == Guid.Empty)
							continue;

						var moduleEntity = db.modules.FirstOrDefault(x => x.id == moduleId);
						var moduleItemEntity = db.module_items.FirstOrDefault(x => x.id == moduleItemId);

						items.Add(new WorkspaceFilterPostItem
						{
							WorkspaceId = postedWorkspaceId,
							ModuleId = moduleId,
							ModuleName = moduleEntity != null ? moduleEntity.name : string.Empty,
							ModuleItemName = moduleItemEntity != null ? moduleItemEntity.name : string.Empty,
							ModuleItemId = moduleItemId,
							Prefix = prefixx,
							IsMain = isMain,
							ForeignItemId = foreignItemId,
							SortOrder = sortOrder
						});
					}

					items = items
						.OrderBy(x => x.SortOrder)
						.ThenBy(x => x.ModuleName)
						.ThenBy(x => x.ModuleItemName)
						.ToList();

					var json = JsonConvert.SerializeObject(items).Replace("'", "''");

					Helper.ExecuteQuery(
						"UPDATE system_workspaces SET display_filters = '" + json + "' WHERE id = '" + postedWorkspaceId + "'",
						Helper.GetDataSessionConnectionString(sessions)
					);

					return Ok(return_url);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error saving workspace filter");
					return Ok("error");
				}
			}
			else if (actionName == "delete")
            {

                
                var mid = Guid.Parse(module);

               


                var m = db.modules.Single(f => f.id == mid);
                m.data_source = Helper.GetDataSessionConnectionString(sessions);

                var result = Helper.DeleteModule(m, data, AppUser);
                //return Redirect(return_url);
                return Ok(result);



            }
            else if (actionName == "delete-module")
            {

                var mid = Guid.Parse(module);
                string result = Helper.DeleteModule(mid, sessions, db);
                _logger.LogInformation("Deleting Module: " + result);
                return Redirect(return_url);
            }
			else if (actionName == "delete-all-module-items")
			{

				var mid = Guid.Parse(module);
				string result = Helper.DeleteAllModuleItems(mid, sessions, db);
				return Redirect(return_url);
			}
			else if (actionName == "import-module")
            {

                
                string result = Helper.ImportModule(data, page, sessions);
                _logger.LogInformation("Importing Module: " + result);
                return View(model);
            }
            else if (actionName == "clear-system")
			{
				Helper.ClearSystem(db, Helper.GetDataSessionConnectionString(sessions),sessions);
				return Redirect(return_url);
			}
			else if (actionName == "delete-module-item")
			{
				var id = Guid.Parse(data);
				Helper.DeleteModuleItem(id, Helper.GetSessionConnectionString(sessions), Helper.GetDataSessionConnectionString(sessions));
				return View(model);
			}
            else if (actionName == "changeTransactionMethod")
            {
                Dictionary<string, string> dick = new Dictionary<string, string>();
                dick.Add("payment_method", param);

                module m = model.SystemDb.modules.Single(f => f.slug == "system_invoices");
                var pg = m.module_pages.Single(f => f.name == "Change Payment Method");
                pg.module.data_source = Helper.GetDataSessionConnectionString(sessions);

                Helper.SystemLog("changeTransactionMethod", Newtonsoft.Json.JsonConvert.SerializeObject(dick), "Info", sessions);

                try
                {
                    var log = Helper.UpdateModulePageDataAPI(pg, data, "", dick, sessions, Helper.GetSessionConnectionString(sessions));
                    Helper.SystemLog("changeTransactionMethod", "Result: " + log, "Info", sessions);
                }
                catch (Exception ex)
                {
                    Helper.SystemLog("changeTransactionMethod", ex.Message, "Error", sessions);
                }



                return View(model);
            }
            else if (actionName == "reset-filter")
			{
                var mid = module;
                HttpContext.Session.Remove(mid + "SearchWhere");

                HttpContext.Session.Remove(mid + "Page");

				 return Redirect(return_url);
			}
            else if (actionName == "clear-filter")
            {
                var removes = new List<String>();
                foreach (var s in HttpContext.Session.Keys)
                {
                    if (s.StartsWith("filter_" +data))
                    {
                        removes.Add(s);
                    }

                }
                foreach (var r in removes)
                {
                    HttpContext.Session.Remove(r);
                }

                return Redirect(return_url);
            }

            else
            {
                return View(model);
            }
        }

        [AllowAnonymous]
        public Task<IActionResult> Download([FromQuery] long id, CancellationToken cancellationToken) =>
            LegacyAttachment(id, download: true, cancellationToken);

        [AllowAnonymous]
        public Task<IActionResult> Image([FromQuery] long id, CancellationToken cancellationToken) =>
            LegacyAttachment(id, download: false, cancellationToken);

		[AllowAnonymous]
        public IActionResult Document([FromQuery] Guid module, Guid field, int data, Guid pfield)
        {

            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            

            string folderName = "Temp";
            string webRootPath = _hostEnvironment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            var fileName = Guid.NewGuid().ToString() + ".pdf";
            string fullPath = Path.Combine(newPath, fileName);

            // save pdf document
            //doc.Save();

            // close pdf document
            //doc.Close();


            if (PdfSharpCore.Fonts.GlobalFontSettings.FontResolver is null)
            {
                GlobalFontSettings.FontResolver = new FontResolver();
            }
            var document = new PdfDocument();
            PdfPage page = document.AddPage();

            var gfx = XGraphics.FromPdfPage(page);
            var font = new XFont("Arial", 11, XFontStyle.Regular);

            var textColor = XBrushes.Black;
            var layout = new XRect(20, 20, page.Width, page.Height);
            var format = XStringFormats.TopLeft;
            var htmlString = Helper.ProcessDocument(module, field, pfield, data, db, sessions);

            gfx.DrawString(htmlString, font, textColor, layout, format);

            

            document.Save(fullPath);

            //document.Save();

            document.Close();


            return File("/Temp/" + fileName, "application/pdf");
        }

        [AllowAnonymous]
        public IActionResult Preview([FromQuery] Guid module, Guid field, int data, Guid pfield)
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            AppUser = db.users.Single(f => f.username == User.Identity.Name);
            ViewBag.Document = Helper.ProcessDocument(module, field, pfield, data, db, sessions, Helper.GetDataSessionConnectionString(sessions));


            return View();
        }

        public IActionResult DownloadReport([FromQuery] int data)
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            AppUser = db.users.Single(f => f.username == User.Identity.Name);
            var report = db.system_reports.Single(f => f.id == data);
            var datatable = Helper.GetQueryDataTable(HttpContext.Session.GetString("Report_" + data.ToString()).ToString(),Helper.GetDataSessionConnectionString(sessions));
            var csv = Helper.dtTableToCSV(datatable);
            var content = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv));
            var contentType = "text/csv";
            var fileName = report.report_name + ".csv";
            return File(content, contentType, fileName);
        }

        public IActionResult DeleteFile([FromQuery] int id, Guid module, Guid item, int data, string return_url)
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
          
            Helper.DeleteFile(id, module, item, data, db, Helper.GetDataSessionConnectionString(sessions));
            return Redirect(return_url);
        }

		public IActionResult ImportItems([FromQuery] int id, Guid module, Guid item, int data, string return_url)
		{
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));

			Helper.DeleteFile(id, module, item, data, db, Helper.GetDataSessionConnectionString(sessions));
			return Redirect(return_url);
		}

		public ActionResult DeleteModule(int id)
		{
			return View();
		}
        public ActionResult UpdateSystemModule(string id )
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            List<PlatformSystem> sys = BSAB_RegulatGen.Helper.GetPlatformSystem();
            foreach (var s in sys)
            {
                if (s.AppDb != "SYSTEM")
                {
                    List<string> excludes = new List<string>();
                    excludes.Add("modules");
                    excludes.Add("module_items");
                    excludes.Add("module_page_items");
                    excludes.Add("module_pages");
                    excludes.Add("process_definitions");
                    excludes.Add("task_definitions");

                    Guid mid = Guid.Parse(id);


                    foreach (var m in db.modules.Where(f => (f.module_type_id == 1 || f.module_type_id == 8) && f.id == mid))
                    {

                        if (!excludes.Contains(m.database_table))
                        {
                            try
                            {
                                BSABEntities destDB = new BSABEntities(Helper.GetSessionConnectionString(sessions).Replace("SYSTEM", s.AppDb));
                                try
                                {
                                    bool isNewModule = false;
                                    module destModule = null;
                                    try
                                    {
                                        destModule = destDB.modules.Single(f => f.slug == m.slug);
                                    }
                                    catch (Exception ex)
                                    {
                                        destModule = new module();

                                        destModule.name = m.name;
                                        destModule.slug = m.slug;
                                        destModule.icon = m.icon;
                                        destModule.alias = m.alias;
                                        destModule.sort_order = m.sort_order;
                                        destModule.description = m.description;
                                        destModule.url = m.url;
                                        destModule.unique_type = m.unique_type;
                                        destModule.id = m.id;
                                        destModule.is_active = m.is_active;
                                        destModule.is_deleted = m.is_deleted;
                                        destModule.is_show = m.is_show;
                                        destModule.database_table = m.database_table;
                                        destModule.page_subtitle = m.page_subtitle;
                                        destModule.page_title = m.page_title;
                                        destModule.version = m.version;
                                        destModule.system_component = m.system_component;
                                        destModule.module_type_id = m.module_type_id;

                                        destDB.modules.Add(destModule);
                                        try
                                        {
                                            destDB.SaveChanges();
                                            isNewModule = true;

                                        }
                                        catch (Exception ex1)
                                        {
                                            Helper.SystemLog("Systems Update: " + m.database_table, ex1.Message, "Error", sessions);
                                            Helper.SystemLog("Systems Update: " + m.database_table, Newtonsoft.Json.JsonConvert.SerializeObject(ex1), "Error", sessions);
                                        }

                                    }





                                    destModule = destDB.modules.Single(f => f.slug == m.slug);
                                    if (BSAB_RegulatGen.Helper.IsUpdateToDate(m, destModule) == false)
                                    //if (true)
                                    {
                                        destModule.icon = m.icon;
                                        destModule.alias = m.alias;
                                        destModule.sort_order = m.sort_order;
                                        destModule.description = m.description;
                                        destModule.url = m.url;
                                        destModule.module_type_id = m.module_type_id;
                                        destDB.SaveChanges();
                                        //Add//Update Items
                                        foreach (var i in m.module_items)
                                        {
                                            try
                                            {
                                                module_items ii = destModule.module_items.Single(f => f.slug == i.slug);
                                                ii.datatable = i.datatable;
                                                ii.@readonly = i.@readonly;
                                                ii.where_query = i.where_query;
                                                ii.condition = i.condition;
                                                ii.control_type_id = i.control_type_id;
                                                ii.dataenum = i.dataenum;
                                                ii.data_source = i.data_source;
                                                ii.data_type_id = i.data_type_id;
                                                ii.default_value = i.default_value;
                                                ii.disabled = i.disabled;
                                                ii.help = i.help;
                                                ii.icon = i.icon;
                                                ii.is_required = i.is_required;
                                                ii.length = i.length;
                                                ii.parsable = i.parsable;
                                                ii.placeholder = i.placeholder;
                                                ii.sort_order = i.sort_order;
                                                ii.style = i.style;
                                                ii.validation = i.validation;
                                                if (i.foreign_module_id != null)
                                                {
                                                    if (i.module1 != null)
                                                    {
                                                        module ffmm = destDB.modules.Single(f => f.slug == i.module1.slug);
                                                        if (ffmm != null)
                                                        {
                                                            ii.foreign_module_id = ffmm.id;
                                                        }
                                                    }
                                                }
                                                destDB.SaveChanges();
                                            }
                                            catch (Exception ex)
                                            {
                                                module_items ii = new module_items();
                                                ii.@readonly = i.@readonly;
                                                ii.condition = i.condition;
                                                ii.name = i.name;
                                                ii.control_type_id = i.control_type_id;
                                                ii.dataenum = i.dataenum;
                                                ii.database_column = i.database_column;
                                                ii.datatable = i.datatable;
                                                ii.where_query = i.where_query;
                                                ii.data_source = i.data_source;
                                                ii.data_type_id = i.data_type_id;
                                                ii.default_value = i.default_value;
                                                ii.disabled = i.disabled;
                                                ii.help = i.help;
                                                ii.icon = i.icon;
                                                ii.slug = i.slug;
                                                ii.is_required = i.is_required;
                                                ii.length = i.length;
                                                ii.parsable = i.parsable;
                                                ii.placeholder = i.placeholder;
                                                ii.sort_order = i.sort_order;
                                                ii.style = i.style;
                                                ii.validation = i.validation;
                                                if (i.foreign_module_id != null)
                                                {
                                                    if (i.module1 != null)
                                                    {
                                                        module ffmm = destDB.modules.Single(f => f.slug == i.module1.slug);
                                                        if (ffmm != null)
                                                        {
                                                            ii.foreign_module_id = ffmm.id;
                                                        }
                                                    }
                                                }
                                                ii.is_deleted = false;
                                                ii.id = Guid.NewGuid();
                                                ii.module_id = destModule.id;
                                                _logger.LogInformation("Module Item:" + Newtonsoft.Json.JsonConvert.SerializeObject(ii));
                                                destDB.module_items.Add(ii);
                                                destDB.SaveChanges();
                                            }

                                        }
                                        try
                                        {
                                            //Remove Items
                                            List<module_items> remove = new List<module_items>();
                                            foreach (var i in destModule.module_items)
                                            {
                                                try
                                                {
                                                    var ii = m.module_items.Single(f => f.slug == i.slug);
                                                }
                                                catch (Exception e)
                                                {
                                                    remove.Add(i);
                                                }
                                            }
                                            foreach (var r in remove)
                                            {
                                               // destModule.module_items.Remove(r);
                                                Helper.DeleteModuleItem(r.id, Helper.GetSessionConnectionString(sessions).Replace("SYSTEM", s.AppDb), Helper.GetDataSessionConnectionString(sessions).Replace("SYSTEM", s.AppDb));
                                            }
                                            //destDB.SaveChanges();
                                        }
                                        catch (Exception ee)
                                        {
                                            //_logger.LogError("System Deployment Error: Remove Items: " + ee.Message);
                                            //_logger.LogError("System Deployment Error: Remove Items: " + ee.StackTrace);
                                        }



                                        //Update Mdoule Pages
                                        foreach (var mp in m.module_pages)
                                        {
                                            Helper.SystemLog("System Update: Module Page: " + mp.name, "Started", "Info", sessions);
                                            try
                                            {
                                                module_pages mmpp = destModule.module_pages.Single(f => f.name == mp.name);

                                                mmpp.icon = mp.icon;
                                                mmpp.where_query = mp.where_query;
                                                mmpp.add_page = mp.add_page;
                                                mmpp.edit_page = mp.edit_page;
                                                mmpp.condition = mp.condition;
                                                mmpp.delete_trigger = mp.delete_trigger;
                                                mmpp.insert_trigger = mp.insert_trigger;
                                                mmpp.update_trigger = mp.update_trigger;
                                                mmpp.description = mp.description;
                                                mmpp.hide_until_search = mp.hide_until_search;
                                                mmpp.label = mp.label;
                                                mmpp.layout = mp.layout;
                                                mmpp.type = mp.type;
                                                mmpp.style = mp.style;
                                                mmpp.show_page = mp.show_page;
                                                destDB.SaveChanges();
                                                Helper.SystemLog("System Update: " + mp.name, "Module Page Saved", "Info", sessions);

                                            }
                                            catch (Exception ex)
                                            {
                                                Helper.SystemLog("System Update: " + mp.name, "Module Page Not Found", "Info", sessions);
                                                try
                                                {
                                                    if (isNewModule == false)
                                                    {
                                                        module_pages mmpp = new module_pages();
                                                        mmpp.id = mp.id;
                                                        mmpp.module_id = mp.module_id;
                                                        mmpp.name = mp.name;
                                                        mmpp.page_type_id = mp.page_type_id;
                                                        mmpp.icon = mp.icon;
                                                        mmpp.where_query = mp.where_query;
                                                        mmpp.add_page = mp.add_page;
                                                        mmpp.edit_page = mp.edit_page;
                                                        mmpp.condition = mp.condition;
                                                        mmpp.delete_trigger = mp.delete_trigger;
                                                        mmpp.insert_trigger = mp.insert_trigger;
                                                        mmpp.update_trigger = mp.update_trigger;
                                                        mmpp.description = mp.description;
                                                        mmpp.hide_until_search = mp.hide_until_search;
                                                        mmpp.label = mp.label;
                                                        mmpp.layout = mp.layout;
                                                        mmpp.type = mp.type;
                                                        mmpp.style = mp.style;
                                                        mmpp.show_page = mp.show_page;
                                                        destModule.module_pages.Add(mmpp);
                                                        destDB.SaveChanges();
                                                        Helper.SystemLog("System Update: " + mp.name, "Module Page Created", "Info", sessions);
                                                    }
                                                    
                                                }
                                                catch (Exception ee)
                                                {
                                                    Helper.SystemLog("System Update: " + mp.name, "Module Page Not Created", "Error", sessions);
                                                    Helper.SystemLog("System Update: " + mp.name, ex.Message, "Error", sessions);
                                                }



                                            }
                                        }
                                        try
                                        {
                                            //Update Module Page Items
                                            foreach (var i in m.module_items)
                                            {
                                                foreach (var mpi in i.module_page_items)
                                                {
                                                    try
                                                    {

                                                        module_page_items mmppii = destDB.module_page_items.Single(f => f.slug == mpi.slug && f.module_items.slug == i.slug && f.module_pages.name == mpi.module_pages.name);
                                                        mmppii.row = mpi.row;
                                                        mmppii.rowspan = mpi.rowspan;
                                                        mmppii.col = mpi.col;
                                                        mmppii.colspan = mpi.colspan;
                                                        mmppii.@readonly = mpi.@readonly;
                                                        mmppii.where_query = mpi.where_query;
                                                        mmppii.default_value = mpi.default_value;
                                                        mmppii.condition = mpi.condition;
                                                        mmppii.control_type_id = mpi.control_type_id;
                                                        mmppii.disabled = mpi.disabled;
                                                        mmppii.icon = mpi.icon;
                                                        mmppii.height = mpi.height;
                                                        mmppii.help = mpi.help;
                                                        mmppii.is_custom_control = mpi.is_custom_control;
                                                        mmppii.is_required = mpi.is_required;
                                                        mmppii.is_show = mpi.is_show;
                                                        mmppii.placeholder = mpi.placeholder;
                                                        mmppii.show_options = mpi.show_options;
                                                        mmppii.style = mpi.style;
                                                        mmppii.type = mpi.type;
                                                        mmppii.validation = mpi.validation;
                                                        mmppii.width = mpi.width;

                                                        destDB.SaveChanges();
                                                        mmppii = destDB.module_page_items.Single(f => f.slug == mpi.slug && f.module_items.slug == i.slug && f.module_pages.name == mpi.module_pages.name);

                                                        if (m.database_table == "entities")
                                                        {

                                                        }
                                                        Helper.SystemLog("System Update: " + i.name, "Module Page Item Saved", "Info", sessions);
                                                        //Helper.SystemLog("System Update:Origin: " + i.name, Newtonsoft.Json.JsonConvert.SerializeObject(mpi), "Info", sessions);
                                                        //Helper.SystemLog("System Update:Destination: " + i.name, Newtonsoft.Json.JsonConvert.SerializeObject(mmppii), "Info", sessions);

                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        Helper.SystemLog("System Update: " + i.name, ex.Message, "Error", sessions);
                                                    }

                                                }
                                            }
                                            destDB.SaveChanges();

                                        }
                                        catch (Exception ee)
                                        {

                                            Helper.SystemLog("System Deployment Error:", " Updating Module Pages Items: " + ee.Message, "Error", sessions);
                                            Helper.SystemLog("System Deployment Error:", Newtonsoft.Json.JsonConvert.SerializeObject(ee), "Error", sessions);

                                        }




                                        var log = BSAB_RegulatGen.Helper.DeployModule(m.slug, sessions, s.AppDb);
                                        Helper.SystemLog("System Deployment Error:", log, "Error", sessions);
                                        //_logger.LogInformation("Deployment Log: " + log);
                                    }

                                }
                                catch (Exception ee)
                                {
                                    Helper.SystemLog("Deployment Error: 2", ee.Message, "Error", sessions);
                                    Helper.SystemLog("Deployment Error: 2", ee.StackTrace, "Error", sessions);

                                }


                            }
                            catch (Exception e)
                            {
                                Helper.SystemLog("Deployment Error: 1", e.Message, "Error", sessions);
                                Helper.SystemLog("Deployment Error: 1", e.StackTrace, "Error", sessions);

                            }
                        }


                    }
                    //Update Meta Data
                    string result = string.Empty;
                    foreach (var m in db.modules.Where(f => f.module_type_id == 8))
                    {
                        result = result + Helper.UpdateSystemMetaDataModule(m, s.AppDb, sessions);
                    }
                    _logger.LogInformation(result);
                    Helper.SystemLog("System Meta Data Update: " + s.AppDb, result, "Info", sessions);
                }
            }
            return Redirect("/Module/Developer");
        }


        public ActionResult UpdateSystemModules()
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            List<PlatformSystem> sys = BSAB_RegulatGen.Helper.GetPlatformSystem();
            foreach (var s in sys)
            {
                if (s.AppDb != "SYSTEM")
                {
                    List<string> excludes = new List<string>();
                    excludes.Add("modules");
                    excludes.Add("module_items");
                    excludes.Add("module_page_items");
                    excludes.Add("module_pages");
                    foreach (var m in db.modules.Where(f => f.module_type_id == 1 || f.module_type_id == 8))
                    {
                        if (!excludes.Contains(m.database_table))
                        {
                            try
                            {
                                BSABEntities destDB = new BSABEntities(Helper.GetSessionConnectionString(sessions).Replace("SYSTEM", s.AppDb));
                                try
                                {

                                    module destModule = null;
                                    try
                                    {
                                        destModule = destDB.modules.Single(f => f.slug == m.slug);
                                    }
                                    catch (Exception ex)
                                    {
                                        destModule = new module();

                                        destModule.name = m.name;
                                        destModule.slug = m.slug;
                                        destModule.icon = m.icon;
                                        destModule.alias = m.alias;
                                        destModule.sort_order = m.sort_order;
                                        destModule.description = m.description;
                                        destModule.url = m.url;
                                        destModule.unique_type = m.unique_type;
                                        destModule.id = m.id;
                                        destModule.is_active = m.is_active;
                                        destModule.is_deleted = m.is_deleted;
                                        destModule.is_show = m.is_show;
                                        destModule.database_table = m.database_table;
                                        destModule.page_subtitle = m.page_subtitle;
                                        destModule.page_title = m.page_title;
                                        destModule.version = m.version;
                                        destModule.system_component = m.system_component;
                                        destModule.module_type_id = m.module_type_id;

                                        destDB.modules.Add(destModule);
                                        try
                                        {
                                            destDB.SaveChanges();

                                        }
                                        catch (Exception ex1)
                                        {
                                            //Helper.SystemLog("Systems Update: " + m.database_table, ex1.Message, "Error", sessions);
                                            //Helper.SystemLog("Systems Update: " + m.database_table, Newtonsoft.Json.JsonConvert.SerializeObject(ex1), "Error", sessions);
                                        }

                                    }





                                    destModule = destDB.modules.Single(f => f.slug == m.slug);
                                    if (BSAB_RegulatGen.Helper.IsUpdateToDate(m, destModule) == false)
                                    //if (true)
                                    {
                                        destModule.icon = m.icon;
                                        destModule.alias = m.alias;
                                        destModule.sort_order = m.sort_order;
                                        destModule.description = m.description;
                                        destModule.url = m.url;
                                        destModule.module_type_id = m.module_type_id;
                                        destDB.SaveChanges();
                                        //Add//Update Items
                                        foreach (var i in m.module_items)
                                        {
                                            try
                                            {
                                                module_items ii = destModule.module_items.Single(f => f.slug == i.slug);
                                                ii.datatable = i.datatable;
                                                ii.@readonly = i.@readonly;
                                                ii.where_query = i.where_query;
                                                ii.condition = i.condition;
                                                ii.control_type_id = i.control_type_id;
                                                ii.dataenum = i.dataenum;
                                                ii.data_source = i.data_source;
                                                ii.data_type_id = i.data_type_id;
                                                ii.default_value = i.default_value;
                                                ii.disabled = i.disabled;
                                                ii.help = i.help;
                                                ii.icon = i.icon;
                                                ii.is_required = i.is_required;
                                                ii.length = i.length;
                                                ii.parsable = i.parsable;
                                                ii.placeholder = i.placeholder;
                                                ii.sort_order = i.sort_order;
                                                ii.style = i.style;
                                                ii.validation = i.validation;
                                                if (i.foreign_module_id != null)
                                                {
                                                    if (i.module1 != null)
                                                    {
                                                        module ffmm = destDB.modules.Single(f => f.slug == i.module1.slug);
                                                        if (ffmm != null)
                                                        {
                                                            ii.foreign_module_id = ffmm.id;
                                                        }
                                                    }
                                                }
                                                destDB.SaveChanges();
                                            }
                                            catch (Exception ex)
                                            {
                                                module_items ii = new module_items();
                                                ii.@readonly = i.@readonly;
                                                ii.condition = i.condition;
                                                ii.name = i.name;
                                                ii.control_type_id = i.control_type_id;
                                                ii.dataenum = i.dataenum;
                                                ii.database_column = i.database_column;
                                                ii.datatable = i.datatable;
                                                ii.where_query = i.where_query;
                                                ii.data_source = i.data_source;
                                                ii.data_type_id = i.data_type_id;
                                                ii.default_value = i.default_value;
                                                ii.disabled = i.disabled;
                                                ii.help = i.help;
                                                ii.icon = i.icon;
                                                ii.slug = i.slug;
                                                ii.is_required = i.is_required;
                                                ii.length = i.length;
                                                ii.parsable = i.parsable;
                                                ii.placeholder = i.placeholder;
                                                ii.sort_order = i.sort_order;
                                                ii.style = i.style;
                                                ii.validation = i.validation;
                                                if (i.foreign_module_id != null)
                                                {
                                                    if (i.module1 != null)
                                                    {
                                                        module ffmm = destDB.modules.Single(f => f.slug == i.module1.slug);
                                                        if (ffmm != null)
                                                        {
                                                            ii.foreign_module_id = ffmm.id;
                                                        }
                                                    }
                                                }
                                                ii.is_deleted = false;
                                                ii.id = Guid.NewGuid();
                                                ii.module_id = destModule.id;
                                                _logger.LogInformation("Module Item:" + Newtonsoft.Json.JsonConvert.SerializeObject(ii));
                                                destDB.module_items.Add(ii);
                                                destDB.SaveChanges();
                                            }

                                        }
                                        try
                                        {
                                            //Remove Items
                                            List<module_items> remove = new List<module_items>();
                                            foreach (var i in destModule.module_items)
                                            {
                                                try
                                                {
                                                    var ii = m.module_items.Single(f => f.slug == i.slug);
                                                }
                                                catch (Exception e)
                                                {
                                                    remove.Add(i);
                                                }
                                            }
                                            foreach (var r in remove)
                                            {
                                                destModule.module_items.Remove(r);
                                            }
                                            destDB.SaveChanges();
                                        }
                                        catch (Exception ee)
                                        {
                                            //_logger.LogError("System Deployment Error: Remove Items: " + ee.Message);
                                            //_logger.LogError("System Deployment Error: Remove Items: " + ee.StackTrace);
                                        }



                                        //Update Mdoule Pages
                                        foreach (var mp in m.module_pages)
                                        {
                                            Helper.SystemLog("System Update: Module Page: " + mp.name, "Started", "Info", sessions);
                                            try
                                            {
                                                module_pages mmpp = destModule.module_pages.Single(f => f.name == mp.name);

                                                mmpp.icon = mp.icon;
                                                mmpp.where_query = mp.where_query;
                                                mmpp.add_page = mp.add_page;
                                                mmpp.edit_page = mp.edit_page;
                                                mmpp.condition = mp.condition;
                                                mmpp.delete_trigger = mp.delete_trigger;
                                                mmpp.insert_trigger = mp.insert_trigger;
                                                mmpp.update_trigger = mp.update_trigger;
                                                mmpp.description = mp.description;
                                                mmpp.hide_until_search = mp.hide_until_search;
                                                mmpp.label = mp.label;
                                                mmpp.layout = mp.layout;
                                                mmpp.type = mp.type;
                                                mmpp.style = mp.style;
                                                mmpp.show_page = mp.show_page;
                                                destDB.SaveChanges();
                                                Helper.SystemLog("System Update: " + mp.name, "Module Page Saved", "Info", sessions);

                                            }
                                            catch (Exception ex)
                                            {
                                                Helper.SystemLog("System Update: " + mp.name, "Module Page Not Found", "Info", sessions);
                                                try
                                                {
                                                    module_pages mmpp = new module_pages();
                                                    mmpp.id = mp.id;
                                                    mmpp.module_id = mp.module_id;
                                                    mmpp.name = mp.name;
                                                    mmpp.page_type_id = mp.page_type_id;
                                                    mmpp.icon = mp.icon;
                                                    mmpp.where_query = mp.where_query;
                                                    mmpp.add_page = mp.add_page;
                                                    mmpp.edit_page = mp.edit_page;
                                                    mmpp.condition = mp.condition;
                                                    mmpp.delete_trigger = mp.delete_trigger;
                                                    mmpp.insert_trigger = mp.insert_trigger;
                                                    mmpp.update_trigger = mp.update_trigger;
                                                    mmpp.description = mp.description;
                                                    mmpp.hide_until_search = mp.hide_until_search;
                                                    mmpp.label = mp.label;
                                                    mmpp.layout = mp.layout;
                                                    mmpp.type = mp.type;
                                                    mmpp.style = mp.style;
                                                    mmpp.show_page = mp.show_page;
                                                    destModule.module_pages.Add(mmpp);
                                                    destDB.SaveChanges();
                                                    Helper.SystemLog("System Update: " + mp.name, "Module Page Created", "Info", sessions);
                                                }
                                                catch (Exception ee)
                                                {
                                                    Helper.SystemLog("System Update: " + mp.name, "Module Page Not Created", "Error", sessions);
                                                    Helper.SystemLog("System Update: " + mp.name, ex.Message, "Error", sessions);
                                                }
                                                
                                                

                                            }
                                        }
                                        try
                                        {
                                            //Update Module Page Items
                                            foreach (var i in m.module_items)
                                            {
                                                foreach (var mpi in i.module_page_items)
                                                {
                                                    try
                                                    {

                                                        module_page_items mmppii = destDB.module_page_items.Single(f => f.slug == mpi.slug && f.module_items.slug == i.slug && f.module_pages.name == mpi.module_pages.name);
                                                        mmppii.row = mpi.row;
                                                        mmppii.rowspan = mpi.rowspan;
                                                        mmppii.col = mpi.col;
                                                        mmppii.colspan = mpi.colspan;
                                                        mmppii.@readonly = mpi.@readonly;
                                                        mmppii.where_query = mpi.where_query;
                                                        mmppii.default_value = mpi.default_value;
                                                        mmppii.condition = mpi.condition;
                                                        mmppii.control_type_id = mpi.control_type_id;
                                                        mmppii.disabled = mpi.disabled;
                                                        mmppii.icon = mpi.icon;
                                                        mmppii.height = mpi.height;
                                                        mmppii.help = mpi.help;
                                                        mmppii.is_custom_control = mpi.is_custom_control;
                                                        mmppii.is_required = mpi.is_required;
                                                        mmppii.is_show = mpi.is_show;
                                                        mmppii.placeholder = mpi.placeholder;
                                                        mmppii.show_options = mpi.show_options;
                                                        mmppii.style = mpi.style;
                                                        mmppii.type = mpi.type;
                                                        mmppii.validation = mpi.validation;
                                                        mmppii.width = mpi.width;

                                                        destDB.SaveChanges();
                                                        mmppii = destDB.module_page_items.Single(f => f.slug == mpi.slug && f.module_items.slug == i.slug && f.module_pages.name == mpi.module_pages.name);

                                                        if (m.database_table == "entities")
                                                        {
                                                            
                                                        }
                                                        Helper.SystemLog("System Update: " + i.name, "Module Page Item Saved", "Info", sessions);
                                                        //Helper.SystemLog("System Update:Origin: " + i.name, Newtonsoft.Json.JsonConvert.SerializeObject(mpi), "Info", sessions);
                                                        //Helper.SystemLog("System Update:Destination: " + i.name, Newtonsoft.Json.JsonConvert.SerializeObject(mmppii), "Info", sessions);
                                                        
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        Helper.SystemLog("System Update: " + i.name, ex.Message, "Error", sessions);
                                                    }

                                                }
                                            }
                                            destDB.SaveChanges();

                                        }
                                        catch (Exception ee)
                                        {

                                            Helper.SystemLog("System Deployment Error:"," Updating Module Pages Items: " + ee.Message, "Error", sessions);
                                            Helper.SystemLog("System Deployment Error:", Newtonsoft.Json.JsonConvert.SerializeObject(ee), "Error", sessions);

                                        }


                                        var log = BSAB_RegulatGen.Helper.DeployModule(m.slug, sessions, s.AppDb);
                                        Helper.SystemLog("System Deployment Error:", log, "Error", sessions);
                                        //_logger.LogInformation("Deployment Log: " + log);
                                    }

                                }
                                catch (Exception ee)
                                {
                                    Helper.SystemLog("Deployment Error: 2", ee.Message, "Error", sessions);
                                    Helper.SystemLog("Deployment Error: 2", ee.StackTrace, "Error", sessions);

                                }


                            }
                            catch (Exception e)
                            {
                                Helper.SystemLog("Deployment Error: 1", e.Message, "Error", sessions);
                                Helper.SystemLog("Deployment Error: 1", e.StackTrace, "Error", sessions);

                            }
                        }
                     
                       
                    }
                    //Update Meta Data
                    string result = string.Empty;
                    foreach (var m in db.modules.Where(f => f.module_type_id == 8))
                    {
                        result = result + Helper.UpdateSystemMetaDataModule(m, s.AppDb, sessions);
                    }
                    _logger.LogInformation(result);
                    Helper.SystemLog("System Meta Data Update: " + s.AppDb, result, "Info",sessions);
                }
            }
            return Redirect("/Module/Developer");
        }

        // GET: ActionController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ActionController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ActionController/Create
        [HttpPost]
        public ActionResult ImportModuleItems(IFormCollection collection)
        {
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));
			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			foreach (var f in collection.Files)
			{
				if (f.Name == "import_file")
				{
					string fileContent = "";

					using (var reader = new StreamReader(f.OpenReadStream()))
					{
						fileContent = reader.ReadToEnd();
					}
					if (fileContent != "")
					{
						var result = Helper.ImportModuleLineItems(fileContent, collection["module"].ToString(), sessions, db);
                        Helper.SystemLog("ImportModuleLineItems", result, "Error", sessions);
					}
				}
			}
			return Redirect(collection["return_url"].ToString());
		}

		public ActionResult ImportSystemItems(IFormCollection collection)
		{
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));
			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			foreach (var f in collection.Files)
			{
				if (f.Name == "import_file")
				{
					string fileContent = "";

					using (var reader = new StreamReader(f.OpenReadStream()))
					{
						fileContent = reader.ReadToEnd();
					}
					if (fileContent != "")
					{
						var result = Helper.ImportSystemItems(fileContent, collection["module"].ToString(), sessions, db);
						Helper.SystemLog("ImportSystemItems", result, "Error", sessions);
					}
				}
			}
			return Redirect(collection["return_url"].ToString());
		}
		public ActionResult ImportAllModuleItems(IFormCollection collection)
		{
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));
			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			foreach (var f in collection.Files)
			{
				if (f.Name == "import_file")
				{
					string fileContent = "";

					using (var reader = new StreamReader(f.OpenReadStream()))
					{
						fileContent = reader.ReadToEnd();
					}
					if (fileContent != "")
					{
						var result = Helper.ImportAllModuleItems(fileContent, sessions, db);
						Helper.SystemLog("ImportAllModuleItems", result, "Error", sessions);
					}
				}
			}
			return Redirect(collection["return_url"].ToString());
		}
		public ActionResult DeployAll(string return_url)
		{
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));
			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			List<Guid> ids = new List<Guid>();
            foreach (var m in db.modules.Where(f => f.module_type_id == 2 || f.module_type_id == 3))
            {
				m.data_source = Helper.GetDataSessionConnectionString(sessions);
				bool deploy = BSAB_RegulatGen.BuilderHelper.ReguireDelopyment(m);
                if (deploy)
                {
					ids.Add(m.id);
				}
				
				

			}
            foreach (var i in ids)
            {


                Helper.DeployModule(i, sessions, db);
            }
			return Redirect(return_url);
		}
		public ActionResult ImportAllModules(IFormCollection collection)
		{
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));
			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			foreach (var f in collection.Files)
			{
				if (f.Name == "import_file")
				{
					string fileContent = "";

					using (var reader = new StreamReader(f.OpenReadStream()))
					{
						fileContent = reader.ReadToEnd();
					}
					if (fileContent != "")
					{
						var result = Helper.ImportAllModules(fileContent, sessions, db);
						Helper.SystemLog("ImportAllModules", result, "Error", sessions);
					}
				}
			}
			return Redirect(collection["return_url"].ToString());
		}


		// GET: ActionController/Edit/5
		public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ActionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ActionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ActionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
