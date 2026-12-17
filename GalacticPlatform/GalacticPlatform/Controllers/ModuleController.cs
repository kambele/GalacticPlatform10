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
using ThePlatformCore.Services;
using ThePlatformCore.Services.Licensing;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
    [Authorize]
    public partial class ModuleController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _hostEnvironment;
        public BSAB_RegulatGen.BSABEntities db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }
        public ModuleController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager, IWebHostEnvironment environment)
        {
            _logger = logger;
            _hostEnvironment = environment;
            userManager = _userManager;
            SignInManager = _SignInManager;

            var User = SignInManager.Context.User;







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
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/?name=" + name);
            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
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

            var mm = db.modules.Single(f => f.slug == name);
            
            //if (mm.module_type_id == 1)
            //{
                
            //    model.Module = model.SystemDb.modules.Single(f => f.slug == name);
            //}
            //else
            //{
            //    model.Module = db.modules.Single(f => f.slug == name);
            //}
			model.Module = db.modules.Single(f => f.slug == name);

			model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.Page = model.Module.module_pages.First(f => f.page_type_id == 4);
            model.Title = model.Page.name + " - " + model.Module.name;
            
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);
            return View(model);
        }
        public ActionResult List(string name, int count)
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/List/?name=" + name);
            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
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
            var mm = db.modules.Single(f => f.slug == name);

            if (mm.module_type_id == 1)
            {

                model.Module = model.SystemDb.modules.Single(f => f.slug == name);
            }
            else
            {
                model.Module = db.modules.Single(f => f.slug == name);
            }
            model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            model.Title = model.Page.name + " - " + model.Module.name;
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);

            return View(model);
        }

        public ActionResult Workboard(string name, string id)
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/Workboard/?name=" + name);
            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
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
            model.Form = new Dictionary<string, string>();
            model.AppUser = AppUser;

            var mm = db.modules.Single(f => f.slug == name);

            if (mm.module_type_id == 1)
            {

                model.Module = model.SystemDb.modules.Single(f => f.slug == name);
            }
            else
            {
                model.Module = db.modules.Single(f => f.slug == name);
            }
            model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            model.Title = model.Page.name + " - " + model.Module.name;


            model.ReturnUrl = "/Module/Workboard/?name=" + name + "&iid=" + id;
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            return View(model);
        }

        public ActionResult Search(string name, string menu)
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/Search/?name=" + name);
            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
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
            if (menu != null)
            {
                var mguid = Guid.Parse(menu);
                model.Menu = db.system_menus.Single(f => f.id == mguid);
            }
            model.Session = sessions;
            model.Form = new Dictionary<string, string>();
            model.AppUser = AppUser;

            var mm = db.modules.Single(f => f.slug == name);

            if (mm.module_type_id == 1)
            {

                model.Module = model.SystemDb.modules.Single(f => f.slug == name);
            }
            else
            {
                model.Module = db.modules.Single(f => f.slug == name);
            }
            model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            model.Title = model.Page.name + " - " + model.Module.name;
            if (menu != null)
            {
                model.ReturnUrl = "/Module/Search/?name=" + name + "&page=" + model.Page.name + "&menu=" + menu;
            }
            else
            {
                model.ReturnUrl = "/Module/Search/?name=" + name + "&page=" + model.Page.name;
            }
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "", sessions);
            return View(model);
        }


        public ActionResult Import(string name, string menu)
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/Import/?name=" + name);
            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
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
            if (menu != null)
            {
                var mguid = Guid.Parse(menu);
                model.Menu = db.system_menus.Single(f => f.id == mguid);
            }
            model.Session = sessions;
            model.Form = new Dictionary<string, string>();
            model.AppUser = AppUser;

            var mm = db.modules.Single(f => f.slug == name);

            if (mm.module_type_id == 1)
            {

                model.Module = model.SystemDb.modules.Single(f => f.slug == name);
            }
            else
            {
                model.Module = db.modules.Single(f => f.slug == name);
            }
            model.Title = "Import " + model.Module.name;
            if (menu != null)
            {
                model.ReturnUrl = "/Module/Import/?name=" + name + "&menu=" + menu;
            }
            else
            {
                model.ReturnUrl = "/Module/Import/?name=" + name + "";
            }

            if (sessions.ContainsKey("ImportFile-" + model.Module.slug))
            {
                var filename = sessions["ImportFile-" + model.Module.slug].ToString();

                Dictionary<int, string> columns = new Dictionary<int, string>();
                var header = Convert.ToInt32(sessions["Import-" + model.Module.slug + "-Header"].ToString());
                if (filename != null)
                {
                    var sFileExtension = Path.GetExtension(filename);
                    using (var sr = new FileStream(filename, FileMode.Open))
                    {
                        ISheet sheet;
                        if (sFileExtension == ".xls")
                        {
                            HSSFWorkbook hssfwb = new HSSFWorkbook(sr); //This will read the Excel 97-2000 formats   
                            sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook   
                        }
                        else
                        {
                            XSSFWorkbook hssfwb = new XSSFWorkbook(sr); //This will read 2007 Excel format   
                            sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook    
                        }
                        IRow headerRow = sheet.GetRow(header - 1); //Get Header Row 
                        int cellCount = headerRow.LastCellNum;

                        for (int j = 0; j < cellCount; j++)
                        {
                            NPOI.SS.UserModel.ICell cell = headerRow.GetCell(j);
                            var key = j;
                            var value = "";
                            if (cell != null && !string.IsNullOrWhiteSpace(cell.ToString()))
                            {

                                value = cell.ToString();
                            }
                            else
                            {
                                value = "Column " + (j + 1);
                            }

                            columns.Add(key, value);

                        }
                        ViewBag.Columns = columns;
                    }



                }






            }
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            return View(model);
        }


        [HttpPost]
        public ActionResult ImportLoading([FromForm] IFormCollection collection)
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
            AppUser = db.users.Single(f => f.username == User.Identity.Name);
            Dictionary<string, string> forms = new Dictionary<string, string>();
            foreach (var c in collection)
            {
                forms.Add(c.Key, c.Value.ToString());

            }

            var slug = collection["ImportFile"].ToString();
            var mm = db.modules.Single(f => f.slug == slug);

            if (mm.module_type_id == 1)
            {

                model.Module = model.SystemDb.modules.Single(f => f.slug == slug);
            }
            else
            {
                model.Module = db.modules.Single(f => f.slug == slug);
            }

            if (sessions.ContainsKey("ImportFile-" + model.Module.slug))
            {
                var filename = sessions["ImportFile-" + model.Module.slug].ToString();

                Dictionary<int, string> columns = new Dictionary<int, string>();
                var header = Convert.ToInt32(sessions["Import-" + model.Module.slug + "-Header"].ToString());
                var start = Convert.ToInt32(sessions["Import-" + model.Module.slug + "-DataStart"].ToString());
                var end = Convert.ToInt32(sessions["Import-" + model.Module.slug + "-DataEnd"].ToString());
                List<Dictionary<string, string>> data = new List<Dictionary<string, string>>();
                if (filename != null)
                {
                    var sFileExtension = Path.GetExtension(filename);
                    using (var sr = new FileStream(filename, FileMode.Open))
                    {
                        ISheet sheet;
                        if (sFileExtension == ".xls")
                        {
                            HSSFWorkbook hssfwb = new HSSFWorkbook(sr); //This will read the Excel 97-2000 formats   
                            sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook   
                        }
                        else
                        {
                            XSSFWorkbook hssfwb = new XSSFWorkbook(sr); //This will read 2007 Excel format   
                            sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook    
                        }
                        IRow headerRow = sheet.GetRow(header); //Get Header Row 
                        int cellCount = headerRow.LastCellNum;

                        for (int j = 0; j < cellCount; j++)
                        {
                            NPOI.SS.UserModel.ICell cell = headerRow.GetCell(j);
                            var key = j;
                            var value = "";
                            if (cell != null && !string.IsNullOrWhiteSpace(cell.ToString()))
                            {

                                value = cell.ToString();
                            }
                            else
                            {
                                value = "Column " + (j + 1);
                            }

                            columns.Add(key, value);

                        }







                        for (int i = (start); i <= end; i++) //Read Excel File 
                        {
                            IRow row = sheet.GetRow(i);

                            Dictionary<string, string> r = new Dictionary<string, string>();
                            foreach (var item in model.Module.module_items)
                            {
                                if (forms.ContainsKey("Import-" + model.Module.slug + "_" + item.database_column))
                                {
                                    if (forms["Import-" + model.Module.slug + "_" + item.database_column] != "")
                                    {
                                        var index = Convert.ToInt32(forms["Import-" + model.Module.slug + "_" + item.database_column]);
                                        if (row.Cells[index] != null)
                                        {
                                            r.Add(item.database_column, row.Cells[index].ToString());
                                        }
                                        else
                                        {
                                            r.Add(item.database_column, "");
                                        }

                                    }
                                }

                            }




                            data.Add(r);

                        }





                        foreach (var d in data)
                        {

                            var page = model.Module.module_pages.First(f => f.page_type_id == 1);
                            foreach (var pi in page.module_page_items)
                            {
                                if (!d.ContainsKey(pi.module_items.database_column))
                                {
                                    pi.is_show = false;
                                }
                            }
                            //var id = Helper.CreateModulePageDataAPI(page, "", "", d, sessions, d);

                            var dick = Helper.CreateData(page.module.database_table, d);
                            if (dick != null)
                            {
                                if (dick.ContainsKey("id"))
                                {
                                    d.Add("Status", "Success");
                                    d.Add("Message", "ID: " + dick["id"].ToString());
                                    d.Add("ID", dick["id"].ToString());
                                }
                                else
                                {
                                    d.Add("Status", "Failed");
                                    d.Add("Message", "Import Failed");
                                    d.Add("ID", "Nothing");
                                }
                            }



                        }

                        ViewBag.ResultData = data;

                        List<string> removes = new List<string>();
                        foreach (var s in sessions)
                        {
                            if (s.Key.StartsWith("ImportFile-" + model.Module.slug))
                            {
                                removes.Add(s.Key);
                            }
                            if (s.Key.StartsWith("Import-" + model.Module.slug))
                            {
                                removes.Add(s.Key);
                            }
                        }
                        foreach (var r in removes)
                        {
                            HttpContext.Session.Remove(r);
                        }
                    }



                }






            }
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            return View(model);
        }

		public ActionResult DynamicVisual(string name, string menu)
		{
			ModuleViewModel model = new ModuleViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			if (!sessions.ContainsKey("ConnectionString"))
			{
				return Redirect("/identity/Account/Login?ReturnUrl=/Module/SearchResult/?name=" + name);
			}
			db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
			model.SystemDb = new BSABEntities();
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

			if (menu != null)
			{
				var mguid = Guid.Parse(menu);
				model.Menu = db.system_menus.Single(f => f.id == mguid);
			}

			model.Session = sessions;
			model.Form = null;
			model.AppUser = AppUser;
			var mm = db.modules.First(f => f.slug == name);

			if (mm.module_type_id == 1)
			{

				model.Module = model.SystemDb.modules.Single(f => f.slug == name);
			}
			else
			{
				model.Module = db.modules.Single(f => f.slug == name);
			}
			model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);

			var query = "";
			if (model.Page.where_query != null)
			{
				if (model.Page.where_query != "")
				{
					query = model.Page.where_query;
				}
			}

			if (sessions.ContainsKey(model.Module.id.ToString() + "SearchWhere"))
			{
				if (query != "")
				{
					query = query + " AND " + sessions[model.Module.id.ToString() + "SearchWhere"];
				}
				else
				{
					query = sessions[model.Module.id.ToString() + "SearchWhere"].ToString();
				}
			}
			if (menu != null)
			{
				model.ReturnUrl = "/Module/Search/?name=" + name + "&page=" + model.Page.name + "&menu=" + menu;
			}
			else
			{
				model.ReturnUrl = "/Module/Search/?name=" + name + "&page=" + model.Page.name;
			}
			model.Title = model.Page.name + " - " + model.Module.name;
			query = Helper.ParseQueryHtml(query, sessions, null);
			ViewBag.Query = query;
			model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
			model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, query, sessions);
			_logger.LogInformation("SearchResult Query: " + query);
			return View(model);
		}


		public ActionResult SearchResult(string name, string menu)
        {
            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/SearchResult/?name=" + name);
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

            if (menu != null)
            {
                var mguid = Guid.Parse(menu);
                model.Menu = db.system_menus.Single(f => f.id == mguid);
            }

            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
            var mm = db.modules.Single(f => f.slug == name);

			model.Module = db.modules.Single(f => f.slug == name);
			model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
			model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);

            var query = "";
            if (model.Page != null)
            {
				if (model.Page.where_query != null)
				{
					if (model.Page.where_query != "")
					{
						query = model.Page.where_query;
					}
				}
			}
            

            if (sessions.ContainsKey(model.Module.id.ToString() + "SearchWhere"))
            {
                if (query != "")
                {
                    query = query + " AND " + sessions[model.Module.id.ToString() + "SearchWhere"];
                }
                else
                {
                    query = sessions[model.Module.id.ToString() + "SearchWhere"].ToString();
                }
            }
            if (menu != null)
            {
                model.ReturnUrl = "/Module/Search/?name=" + name + "&page=" + model.Page.name + "&menu=" + menu;
            }
            else
            {
                model.ReturnUrl = "/Module/Search/?name=" + name + "&page=" + model.Page.name;
            }
            model.Title = model.Page.name + " - " + model.Module.name;
            query = Helper.ParseQueryHtml(query, sessions, null);
            ViewBag.Query = query;
           
            model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, query, sessions);
            Helper.SystemLog("SearchResult", query, "Info", sessions);
            
            return View(model);
        }
        // GET: ModuleController/Details/5
        public ActionResult Details(string id, string tab)
        {


            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/Details/?id=" + id);
            }
            ModuleViewModel model = new ModuleViewModel();
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
            var mid = Guid.Parse(Helper.GetModuleIDFromBase(id));
            var mm = db.modules.Single(f => f.id == mid);

            if (mm.module_type_id == 1)
            {

                model.Module = model.SystemDb.modules.Single(f => f.id == mid);
            }
            else
            {
                model.Module = db.modules.Single(f => f.id == mid);
            }
            AppUser = db.users.Single(f => f.username == User.Identity.Name);

            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);

            model.Id = id;
            var data = UIHelper.GetModuleData(model.Id, sessions);

            var pageName = "Edit " + model.Module.name;

            model.Page = model.Module.module_pages.Where(f => f.page_type_id == 2 && f.name == pageName).First();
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


            var res = "";
            foreach (var s in db.module_items.Where(f => f.foreign_module_id == model.Module.id))
            {
                List<module_items> req = new List<module_items>();
                foreach (var i in s.module.module_items.Where(f => f.module1 != null && f.module1.module_type_id == 7))
                {
                    req.Add(i);
                    //res += "Added: " + i.name + " <br/>";
                }
                foreach (var i in req)
                {
                    Helper.InsertRequiredMeta(i, s, data["id"].ToString(), sessions);
                }
            }

            model.Session = sessions;
            model.AppUser = AppUser;
            model.Db = db;
            model.ReturnUrl = Url.Action("Details", "Module", new { id = id, tab = tab });
            //model.ReturnUrl = "";

            return View(model);
        }


        public ActionResult Create(string name, string page)
        {



            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Module/Create/?name=" + name);
            }
            ModuleViewModel model = new ModuleViewModel();
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
            AppUser = db.users.Single(f => f.username == User.Identity.Name);
            


            var mm = db.modules.Single(f => f.slug == name);

            if (mm.module_type_id == 1)
            {

                model.Module = model.SystemDb.modules.Single(f => f.slug == name);
            }
            else
            {
                model.Module = db.modules.Single(f => f.slug == name);
            }

            if (page == null)
            {
                model.Page = model.Module.module_pages.Single(f => f.name == page);
            }
            else
            {
                model.Page = model.Module.module_pages.Where(f => f.page_type_id == 1).First();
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
            model.AppUser = AppUser;
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.Db = db;
            model.ReturnUrl = Url.Action("Create", "Module", new { name = name, page = page });
            //model.ReturnUrl = "";
            return View(model);
        }

        [ServiceFilter(typeof(AdministrationAccess))]
        [HttpGet]
        public ActionResult Developer(string? id, string? tab, Guid? pageId, bool classic = false)
        {
            if (!HttpContext.Session.HasLicensedFeature(LicenseFeatureCatalog.Developer)) return Forbid();
            if (!classic)
            {
                Guid? moduleId = null;
                if (!string.IsNullOrWhiteSpace(id))
                {
                    if (!Guid.TryParse(id, out var parsed)) return NotFound();
                    moduleId = parsed;
                }
                return View("DeveloperWorkspace", new ModuleDeveloperWorkspace(moduleId, tab, pageId));
            }




            ModuleViewModel model = new ModuleViewModel();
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
                    return Redirect("/identity/Account/Login?ReturnUrl=/Module/Developer/?id=" + id);
                }
                else
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Module/Developer");
                }

            }
            db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            model.SystemDb = new BSABEntities();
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
            //Update/Fix Module
            try
            {
                var index = Guid.Parse(id);
                var m = db.modules.Single(f => f.id == index);
                foreach (var p in m.module_pages)
                {
                    if (p.page_type_id == 1 && (p.icon == null || p.icon == ""))
                    {
                        p.icon = "icon-plus-circle2";
                    }
                    if (p.page_type_id == 2 && (p.icon == null || p.icon == ""))
                    {
                        p.icon = "icon-pencil5 ";
                    }
                    if (p.page_type_id == 3 && (p.icon == null || p.icon == ""))
                    {
                        p.icon = "icon-eye4 ";
                    }

                    if (p.page_type_id == 4 && (p.icon == null || p.icon == ""))
                    {
                        p.icon = "icon-list-unordered  ";
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex) { }
            try
            {
                var index = Guid.Parse(id);
                var m = db.modules.Single(f => f.id == index);
                model.Module = m;
                model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            }
            catch (Exception ex) { }

            model.AppUser = AppUser;
            model.Db = db;
            //model.Title = "Module Developer - " + model.Module.name;



            model.platformSystems = BSAB_RegulatGen.Helper.GetPlatformSystem();
            model.ReturnUrl = Url.Action("Developer", "Module", new { id, tab, classic = true });

            var pageAdd = db.modules.Single(f => f.database_table == "modules").module_pages.First(f => f.page_type_id == 1);
            pageAdd.module.data_source = Helper.GetDataSessionConnectionString(sessions);
            ViewBag.AddModule = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(pageAdd, "Create New Module", "AddModule", model.Form, model.Session, "AddModule", model.ReturnUrl, "Create New Module", "icon-add", "btn btn-primary", null, null, null, false, false, true, true);

            return View(model);

        }




        // POST: ModuleController/Delete/5
        [HttpPost]

        public ActionResult SearchFilter([FromForm] IFormCollection collection)
        {

            Dictionary<string, string> Request = new Dictionary<string, string>();
            foreach (var c in collection)
            {
                Request.Add(c.Key, c.Value.ToString());
            }
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
                        {
                                sessions.Add(s, HttpContext.Session.GetString(s));

                        }
                        if (!sessions.ContainsKey("ConnectionString"))
                        {
                                return Redirect("/identity/Account/Login");
                        }

                        db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
                        var result = ModuleTextFilter.BuildSearch(Request, sessions, db);
            foreach (var r in result)
            {
                HttpContext.Session.SetString(r.Key, r.Value);
            }

            return Redirect(collection["return_url"].ToString());
        }


        // POST: ModuleController/Delete/5
        [HttpPost]

        public ActionResult ImportUpload([FromForm] IFormCollection collection)
        {
            IFormFile file = Request.Form.Files[0];
            string folderName = "Imports";
            string webRootPath = _hostEnvironment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            StringBuilder sb = new StringBuilder();
            if (!Directory.Exists(newPath))
            {
                Directory.CreateDirectory(newPath);
            }
            if (file.Length > 0)
            {
                string sFileExtension = Path.GetExtension(file.FileName).ToLower();
                ISheet sheet;
                string fullPath = Path.Combine(newPath, file.FileName);
                HttpContext.Session.SetString("ImportFile-" + collection["ImportFile"].ToString(), fullPath);

                foreach (var c in collection)
                {
                    HttpContext.Session.SetString(c.Key, c.Value.ToString());

                }
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                    stream.Position = 0;
                }
            }


            return Redirect(collection["return_url"].ToString());
        }




    }
}
