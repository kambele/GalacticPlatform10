using BSAB_Regulat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using NPOI.SS.Formula.Functions;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;
using PdfSharpCore.Utils;
using System;
using System.Security.Cryptography;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public class ActionController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _hostEnvironment;
        public BSAB_Regulat.BSABEntities db { get; set; }
        public BSAB_Regulat.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }

        public ActionController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager, IWebHostEnvironment environment)
        {
            _logger = logger;
            _hostEnvironment = environment;
            userManager = _userManager;
            SignInManager = _SignInManager;
            

            //AppUser = db.users.Single(f => f.username == User.Identity.Name);






        }
        // GET: ActionController
        public ActionResult Index(string name,string actionName, string page, string data, string modalID, string return_url, string prefix, string formID, string module,string param, string autoCols, string hiddens, string silentSave, string silentAdd )
        {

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

            



            ModuleViewModel model = new ModuleViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_Regulat.Helper.GetSessionConnectionString(sessions));
            AppUser = db.users.Single(f => f.username == User.Identity.Name);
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
            

            if (actionName == "deploy-module")
            {
                var id = Convert.ToInt32(param);
                Helper.DeployModule(id, sessions);
                return Redirect(return_url);
            }
            else if (actionName == "auto-sort-module-item")
            {
                Helper.AutoSortModuleItems(param, db);
                return Redirect(return_url);
            }
            else if (actionName == "remove-image")
            {
                Helper.RemoveImage(Convert.ToInt32(param), Convert.ToInt32(data), db);
                return Redirect(return_url);
            }
            else if (actionName == "delete")
            {

                
                var mid = Convert.ToInt32(module);

               


                var m = db.modules.Single(f => f.id == mid);
                m.data_source = Helper.GetDataSessionConnectionString(sessions);

                var result = Helper.DeleteModule(m, data, AppUser);
                return Redirect(return_url);
               // return Ok(result);



            }
            else if (actionName == "delete-module")
            {

                var mid = Convert.ToInt32(module);
                Helper.DeleteModule(mid, Helper.GetDataSessionConnectionString(sessions));
                return Redirect(return_url);
            }
			else if (actionName == "clear-system")
			{
				Helper.ClearSystem(db, Helper.GetDataSessionConnectionString(sessions));
				return Redirect(return_url);
			}
			else if (actionName == "delete-module-item")
			{
				var id = Convert.ToInt32(data);
				Helper.DeleteModuleItem(id, Helper.GetSessionConnectionString(sessions), Helper.GetDataSessionConnectionString(sessions));
				return View(model);
			}
			else if (actionName == "reset-filter")
			{
                var mid = Convert.ToInt32(module);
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
        public IActionResult Download([FromQuery] int id)
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_Regulat.Helper.GetSessionConnectionString(sessions));
            //AppUser = db.users.Single(f => f.username == User.Identity.Name);
            var file = db.files.Single(f => f.id == id);
            var content = new System.IO.MemoryStream(file.content);
            var contentType = file.content_type;
            var fileName = file.filename;
            return File(content, contentType, fileName);
        }
        [AllowAnonymous]
        public IActionResult Document([FromQuery] int module, int field, int data, int pfield)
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
        public IActionResult Preview([FromQuery] int module, int field, int data, int pfield)
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_Regulat.Helper.GetSessionConnectionString(sessions));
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
            db = new BSABEntities(BSAB_Regulat.Helper.GetSessionConnectionString(sessions));
            AppUser = db.users.Single(f => f.username == User.Identity.Name);
            var report = db.system_reports.Single(f => f.id == data);
            var datatable = Helper.GetQueryDataTable(HttpContext.Session.GetString("Report_" + data.ToString()).ToString(),Helper.GetDataSessionConnectionString(sessions));
            var csv = Helper.dtTableToCSV(datatable);
            var content = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv));
            var contentType = "text/csv";
            var fileName = report.report_name + ".csv";
            return File(content, contentType, fileName);
        }

        public IActionResult DeleteFile([FromQuery] int id, int module, int item, int data, string return_url)
        {
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            db = new BSABEntities(BSAB_Regulat.Helper.GetSessionConnectionString(sessions));
          
            Helper.DeleteFile(id, module, item, data, db, Helper.GetDataSessionConnectionString(sessions));
            return Redirect(return_url);
        }

        public ActionResult DeleteModule(int id)
		{
			return View();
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
        [ValidateAntiForgeryToken]
        public ActionResult Post(IFormCollection collection)
        {
            if (collection["ActionName"] == "")
            {

            }
            return View();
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
