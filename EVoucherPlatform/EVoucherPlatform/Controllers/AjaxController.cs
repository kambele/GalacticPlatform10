using BSAB_RegulatGen;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
		public ActionResult ModuleRelated(string id, string data, string column, string return_url, string tab)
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
				model.DataTable = BSAB_RegulatGen.DatabaseHelp.GetAllModuleData(model.Module, " WHERE "+ column +" = '" + data + "' ", 0,"");
                List<FormValue> hiddens = new List<FormValue>();
                hiddens.Add(new FormValue(column, data));
                model.Hiddens = hiddens;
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

            List<LookupObject> list = new List<LookupObject>();




            foreach (var r in (from rr in dt.AsEnumerable() select rr[columnName]).Distinct())
            {
                LookupObject o = new LookupObject();
                o.text = r.ToString();
                o.value = r.ToString();
                list.Add(o);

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