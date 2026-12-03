using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ThePlatformCore.Models;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ThePlatformCore.ViewModel;
using ThePlatformCore.Services;
using System.Data;
using NPOI.HSSF.Record;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
       public BSABEntities db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }

        public HomeController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager)
        {
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager;
           
        }

        
        public IActionResult Index()
        {
            var session = HttpContext.Session;
            if (!EntityProfileSession.HasWorkspace(session))
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = Request.Path.ToString() });

            db = new BSABEntities(session.GetString("ConnectionString"));
            AppUser = EntityProfileSession.FindUser(db, User.Identity?.Name);
            var selected = AppUser == null ? null : EntityProfileSession.FindCurrent(db, AppUser, session);
            if (selected == null || selected.UserProfile.profile_completed != true)
                return RedirectToAction("ContinueSignIn", "Account", new { returnUrl = Request.Path.ToString() });

            EntityProfileSession.Select(session, selected);
            var sessions = EntityProfileSession.Read(session);
            var model = new HomeViewModel
            {
                Entity = selected.Entity,
                User_Profiles = selected.UserProfile,
                SystemDb = new BSABEntities()
            };
            var entityID = selected.Entity.id;
            {
                DataTable inv = Helper.GetQueryDataTable("SELECT * FROM system_invoices WHERE bill_to = '" + entityID + "' AND is_deleted = 0 ORDER BY invoice_date DESC", Helper.GetDataSessionConnectionString(sessions));
                model.Invoices = new List<Invoice>();
                foreach(DataRow row in inv.Rows)
                {
                    var invoice = new Invoice();
                    invoice.InvoiceRow = row;
                    var billFromID = Convert.ToInt32(row["bill_from"]);
                    var billFrom = db.entities.SingleOrDefault(f => f.id == billFromID);
                    invoice.BillFrom = billFrom;
                    var billToID = Convert.ToInt32(row["bill_to"]);
                    var billTo = db.entities.SingleOrDefault(f => f.id == billToID);
                    invoice.BillTo = billTo;
                    invoice.Id = row["id"].ToString();
                    invoice.InvoiceNumber = row["reference"].ToString();
                    invoice.CustomerName = billFrom.entity_name;
                    invoice.Amount = row["total_amount"].ToString();
                    invoice.Status = row["invoice_status"].ToString();
                    try
                    {
                        var pyamentMethodID = Convert.ToInt32(row["payment_method"].ToString());
                        var pyM = DatabaseHelp.GetQueryDataRow("SELECT * FROM transaction_methods WHERE id = '" + pyamentMethodID + "'", Helper.GetDataSessionConnectionString(sessions));
                        invoice.PaymentMethod = pyM["name"].ToString();
                    }
                    catch (Exception ex)
                    {
                        invoice.PaymentMethod = row["payment_method"].ToString();
                    }
                    invoice.Date = DateTime.Parse(row["invoice_date"].ToString()).ToString("dd MMM yyyy");
                    if (row["invoice_due_date"] != null)
                    {
                        if (row["invoice_due_date"].ToString() != String.Empty)
                        {
                            invoice.Date = DateTime.Parse(row["invoice_due_date"].ToString()).ToString("dd MMM yyyy");
                        }

                    }
                    invoice.Description = row["description"].ToString();

                    try
                    {
                        invoice.ParentDataID = Convert.ToInt64(row["child_data"].ToString());
                        if (row["child_module"] != null)
                        {
                            invoice.ParentModuleID = Guid.Parse(row["child_module"].ToString());
                            invoice.ParentModule = db.modules.Single(f => f.id == invoice.ParentModuleID);
                            invoice.ParentModule.data_source = Helper.GetDataSessionConnectionString(sessions);
                            invoice.ParentModulePage = invoice.ParentModule.module_pages.First(f => f.name == "Edit " + invoice.ParentModule.name);
                            invoice.ParentModulePage.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                            invoice.ParentDataRow = DatabaseHelp.GetModuleDataRow(invoice.ParentModule, invoice.ParentDataID.ToString());
                        }
                        
                    }
                    catch (Exception ex)
                    {
                    }
                    
                    invoice.Init();
                    model.Invoices.Add(invoice);
                }


                DataTable onv = Helper.GetQueryDataTable("SELECT * FROM system_invoices WHERE bill_from = '" + entityID + "' AND is_deleted = 0 ORDER BY invoice_date DESC", Helper.GetDataSessionConnectionString(sessions));
                model.Outvoices = new List<Invoice>();
                foreach (DataRow row in onv.Rows)
                {

                    var invoice = new Invoice();
                    invoice.InvoiceRow = row;
                    var billFromID = Convert.ToInt32(row["bill_from"]);
                    var billFrom = db.entities.SingleOrDefault(f => f.id == billFromID);
                    invoice.BillFrom = billFrom;
                    var billToID = Convert.ToInt32(row["bill_to"]);
                    var billTo = db.entities.SingleOrDefault(f => f.id == billToID);
                    invoice.BillTo = billTo;
                    invoice.Id = row["id"].ToString();
                    invoice.InvoiceNumber = row["reference"].ToString();
                    invoice.CustomerName = billFrom.entity_name;
                    invoice.Amount = row["total_amount"].ToString();
                    invoice.Status = row["invoice_status"].ToString();
                    

                    try
                    {
                        var pyamentMethodID = Convert.ToInt32(row["payment_method"].ToString());
                        var pyM = DatabaseHelp.GetQueryDataRow("SELECT * FROM transaction_methods WHERE id = '" + pyamentMethodID + "'", Helper.GetDataSessionConnectionString(sessions));
                        invoice.PaymentMethod = pyM["name"].ToString();
                    }
                    catch (Exception ex)
                    {
                        invoice.PaymentMethod = row["payment_method"].ToString();
                    }
                    
                    invoice.Date = DateTime.Parse(row["invoice_date"].ToString()).ToString("dd MMM yyyy");
                    if (row["invoice_due_date"] != null)
                    {
                        if (row["invoice_due_date"].ToString() != String.Empty) {
                            invoice.Date = DateTime.Parse(row["invoice_due_date"].ToString()).ToString("dd MMM yyyy");
                        }
                        
                    }
                    try
                    {
                        invoice.ParentDataID = Convert.ToInt64(row["child_data"].ToString());
                        if (row["child_module"] != null)
                        {
                            invoice.ParentModuleID = Guid.Parse(row["child_module"].ToString());
                            invoice.ParentModule = db.modules.Single(f => f.id == invoice.ParentModuleID);
                            invoice.ParentModule.data_source = Helper.GetDataSessionConnectionString(sessions);
                            invoice.ParentModulePage = invoice.ParentModule.module_pages.First(f => f.name == "Edit " + invoice.ParentModule.name);
                            invoice.ParentModulePage.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                            invoice.ParentDataRow = DatabaseHelp.GetModuleDataRow(invoice.ParentModule, invoice.ParentDataID.ToString());
                        }

                    }
                    catch (Exception ex)
                    {
                    }

                    invoice.Init();
                    invoice.Description = row["description"].ToString();
                    model.Outvoices.Add(invoice);
                }

            }



            model.InvoiceModule = model.SystemDb.modules.Single(f => f.slug == "system_invoices");
            model.InvoiceModulePage = model.InvoiceModule.module_pages.Single(f => f.name == "Edit System Invoices");
            model.InvoiceChangePage = model.InvoiceModule.module_pages.Single(f => f.name == "Change Payment Method");
            model.InvoiceEnterPaymentPage = model.InvoiceModule.module_pages.Single(f => f.name == "Enter Payment");
            model.InvoicePayEWalletPage = model.InvoiceModule.module_pages.Single(f => f.name == "Pay from Wallet");
            model.Session = sessions;
			model.Form = null;
			model.AppUser = AppUser;
            model.ReturnUrl = "/Home";
            model.Title = "Welcome";
            model.Db = db;
            model.Id = AppUser.id.ToString();
            if (model.AppUser.is_admin == true)
            {
                var depositModule = model.Db.modules.Single(f => f.slug == "transactions");
                var depositPage = depositModule.module_pages.Single(f => f.name == "Make Deposit");
                depositPage.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                var depositView = BuilderHelper.ModalFormHtml(depositPage, "Make a Deposit", "MakeDeposit", model.Form, sessions, "MakeDeposit", model.ReturnUrl, "", "", "", null, null, null, false, false, false, false, "/PostAjax/", true);
                ViewBag.Deposit = depositView;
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
