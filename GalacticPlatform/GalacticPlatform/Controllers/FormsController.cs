using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using ThePlatformCore.Models;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers
{
	[Authorize]
	public class FormsController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public BSAB_RegulatGen.BSABEntities db { get; set; }   
        public BSAB_RegulatGen.user AppUser { get; set; }
        public BSAB_RegulatGen.entity Entity { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
		SignInManager<IdentityUser> SignInManager { get; set; }
		public FormsController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager) {
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager;
            
            var User = SignInManager.Context.User;
			

            
		}
        // GET: ModuleController
        public ActionResult Index()
        {
            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Forms");

            }
            db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                }
            }
            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
            model.Entity = Entity;
            model.Db = db;
            model.ReturnUrl = Url.Action("Index", "Forms");
            var page = db.modules.Single(f => f.database_table == "forms").module_pages.First(f => f.name == "Add Forms");
            page.module.data_source = Helper.GetDataSessionConnectionString(sessions);
            var hiddens = new List<FormValue>();
            hiddens.Add(new FormValue("entity", model.Entity.id.ToString()));
            hiddens.Add(new FormValue("type", "2"));
            hiddens.Add(new FormValue("status", "Active"));
            hiddens.Add(new FormValue("current_seq_number", "0"));
            ViewBag.AddForm = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(page, "Create New Form", "AddForm", model.Form, model.Session, "AddForm", model.ReturnUrl, "Create New Form", "icon-add", "btn btn-primary", null, hiddens, null, true, false,true,false, "/PostAjax/",false, false, 1, "lg", false);

            //model.Module = db.modules.Single(f => f.slug == name);
            //model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            // model.Title = model.Page.name + " - " + model.Module.name;
            // model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "");
            return View(model);
        }
		public ActionResult Forms()
		{
			FormViewModel model = new FormViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			if (!sessions.ContainsKey("ConnectionString"))
			{
				return Redirect("/identity/Account/Login?ReturnUrl=/Forms/Forms");

			}
			db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
			var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
			if (currentEntity != 0)
			{
				var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
				if (userProfile.entity != null)
				{
					Entity = db.entities.Single(f => f.id == userProfile.entity);
				}
			}
			model.Session = sessions;
			model.Form = null;
			model.AppUser = AppUser;
			model.Entity = Entity;
			model.Db = db;
			model.ReturnUrl = Url.Action("Forms", "Forms");
			var page = db.modules.Single(f => f.database_table == "forms").module_pages.First(f => f.page_type_id == 1);
			page.module.data_source = Helper.GetDataSessionConnectionString(sessions);
			var hiddens = new List<FormValue>();
			hiddens.Add(new FormValue("entity", model.Entity.id.ToString()));
			hiddens.Add(new FormValue("type", "2"));
			hiddens.Add(new FormValue("status", "Active"));
			hiddens.Add(new FormValue("current_seq_number", "0"));
			ViewBag.AddForm = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(page, "Create New Form", "AddForm", model.Form, model.Session, "AddForm", model.ReturnUrl, "Create New Form", "icon-add", "btn btn-primary", null, hiddens, null, true, false, true, true);

			//model.Module = db.modules.Single(f => f.slug == name);
			//model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
			// model.Title = model.Page.name + " - " + model.Module.name;
			// model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "");
			return View(model);
		}
		public ActionResult MySubmissions()
		{
			FormViewModel model = new FormViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			if (!sessions.ContainsKey("ConnectionString"))
			{
				return Redirect("/identity/Account/Login?ReturnUrl=/Forms/MySubmissions");

			}
			db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
			var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
			if (currentEntity != 0)
			{
				var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
				if (userProfile.entity != null)
				{
					Entity = db.entities.Single(f => f.id == userProfile.entity);
				}
			}

			model.Submissions = new List<FormSubmission>();
			foreach (var s in db.form_submissions.Where(f => f.creator == AppUser.id && f.is_deleted == false && (f.status == 4 || f.status == 5 || f.status == 6)).OrderByDescending(f => f.created_on))
			{
				var fs = new FormSubmission();
				fs.form_Submissions = s;
				fs.Form = db.forms.Single(f => f.id == s.form);
				fs.Entity = db.entities.Single(f => f.id == fs.Form.entity);
				fs.form_Status = db.form_status.Single(f => f.id == s.status);
				try
				{
					fs.form_Submission_Versions = db.form_submission_versions.Where(f => f.form_submission == s.id).OrderByDescending(f => f.version).First();
				}
				catch (Exception e)
				{

				}
				fs.FormSet = new FormSet();
				fs.FormSet.FormSubmission = fs;
				fs.FormSet.Entity = fs.Entity;
				fs.Creator = db.users.Single(f => f.id == fs.form_Submissions.creator);
				model.Submission = fs;
				foreach (var f in db.forms.Where(ff => ff.form1 == fs.Form.id && ff.is_deleted == false))
				{
					var formItem = new FormSetItem();
					formItem.entity = fs.Entity;
					formItem.Form = f;
					Helper.SystemLog("FormsController", "Form Section Found: " + f.name, "Info", sessions);

					foreach (var ff in db.forms.Where(x => x.form1 == f.id && x.is_deleted == false))
					{
						Helper.SystemLog("FormsController", "Form Section Form: " + ff.name, "Info", sessions);
						Helper.SystemLog("FormsController", "Module Page: " + ff.module_page.ToString(), "Info", sessions);
						var mp = db.module_pages.Single(f => f.id == ff.module_page);
						mp.module.data_source = Helper.GetDataSessionConnectionString(sessions);
						var formSection = new FormSection();
						formSection.FormSectionPage = mp;
						try
						{
							formSection.FormSectionData = db.form_submission_data.First(f => f.submission_version == model.Submission.form_Submission_Versions.id && f.form_module == mp.module_id);
							Helper.SystemLog("FormsController", "FormSectionData: " + Newtonsoft.Json.JsonConvert.SerializeObject(formSection.FormSectionData), "Info", sessions);
							var dataset = DatabaseHelp.GetModuleData(mp.module, formSection.FormSectionData.data.ToString());
							if (dataset != null)
							{
								if (dataset.Rows.Count != 0)
								{
									var rows = dataset.Rows;
									formSection.FormDataRow = rows[0];
								}
							}
							formSection.init();
							formItem.FormSections.Add(formSection);
						}
						catch (Exception e)
						{
							Helper.SystemLog("FormsController", "FormSectionData: Nothing Found", "Error", sessions);
							Helper.SystemLog("FormsController", e.Message, "Error", sessions);
						}

						//mp.module.data_source = "";

					}
					model.Submission.FormSet.FormList.Add(formItem);
					model.Submission.FormSet.init();

				}


				model.Submissions.Add(fs);

			}



			model.Session = sessions;
			model.Form = null;
			model.AppUser = AppUser;
			model.Entity = Entity;
			model.Db = db;
			model.ReturnUrl = Url.Action("MyApplications", "Forms");
			//model.Module = db.modules.Single(f => f.slug == name);
			//model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
			// model.Title = model.Page.name + " - " + model.Module.name;
			// model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "");
			return View(model);
		}

		public ActionResult Drafts()
        {
            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Forms/MySubmissions");

            }
            db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                }
            }

            model.Submissions = new List<FormSubmission>();
            foreach (var s in db.form_submissions.Where(f => f.creator == AppUser.id && f.is_deleted == false && (f.status == 1 || f.status == 2 || f.status == 3)).OrderByDescending(f => f.created_on))
            {
                var fs = new FormSubmission();
                fs.form_Submissions = s;
                fs.Form = db.forms.Single(f => f.id == s.form);
                fs.Entity = db.entities.Single(f => f.id == fs.Form.entity);
                fs.form_Status = db.form_status.Single(f => f.id == s.status);
                try
                {
                    fs.form_Submission_Versions = db.form_submission_versions.Where(f => f.form_submission == s.id).OrderByDescending(f => f.version).First();
                }
                catch (Exception e)
                {

                }
                fs.FormSet = new FormSet();
                fs.FormSet.FormSubmission = fs;
                fs.FormSet.Entity = fs.Entity;
                fs.Creator = db.users.Single(f => f.id == fs.form_Submissions.creator);
                model.Submission = fs;
                foreach (var f in db.forms.Where(ff => ff.form1 == fs.Form.id && ff.is_deleted == false))
                {
                    var formItem = new FormSetItem();
                    formItem.entity = fs.Entity;
                    formItem.Form = f;
                    Helper.SystemLog("FormsController", "Form Section Found: " + f.name, "Info", sessions);

                    foreach (var ff in db.forms.Where(x => x.form1 == f.id && x.is_deleted == false))
                    {
                        Helper.SystemLog("FormsController", "Form Section Form: " + ff.name, "Info", sessions);
                        Helper.SystemLog("FormsController", "Module Page: " + ff.module_page.ToString(), "Info", sessions);
                        var mp = db.module_pages.Single(f => f.id == ff.module_page);
                        mp.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                        var formSection = new FormSection();
                        formSection.FormSectionPage = mp;
                        try
                        {
                            formSection.FormSectionData = db.form_submission_data.First(f => f.submission_version == model.Submission.form_Submission_Versions.id && f.form_module == mp.module_id);
                            Helper.SystemLog("FormsController", "FormSectionData: " + Newtonsoft.Json.JsonConvert.SerializeObject(formSection.FormSectionData), "Info", sessions);
                            var dataset = DatabaseHelp.GetModuleData(mp.module, formSection.FormSectionData.data.ToString());
                            if (dataset != null)
                            {
                                if (dataset.Rows.Count != 0)
                                {
                                    var rows = dataset.Rows;
                                    formSection.FormDataRow = rows[0];
                                }
                            }
                            formSection.init();
                            formItem.FormSections.Add(formSection);
                        }
                        catch (Exception e)
                        {
                            Helper.SystemLog("FormsController", "FormSectionData: Nothing Found", "Error", sessions);
                            Helper.SystemLog("FormsController", e.Message, "Error", sessions);
                        }

                        //mp.module.data_source = "";

                    }
                    model.Submission.FormSet.FormList.Add(formItem);
                    model.Submission.FormSet.init();

                }


                model.Submissions.Add(fs);
                
            }



            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
			model.Entity = Entity;
			model.Db = db;
            model.ReturnUrl = Url.Action("MyApplications", "Forms");
            //model.Module = db.modules.Single(f => f.slug == name);
            //model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            // model.Title = model.Page.name + " - " + model.Module.name;
            // model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "");
            return View(model);
        }
        public ActionResult Submissions()
        {
            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Forms/Submissions");

            }
            db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                }
            }

            model.Submissions = new List<FormSubmission>();
            foreach (var s in db.form_submissions.Where(f => f.entity == Entity.id && f.is_deleted == false).OrderByDescending(f => f.created_on))
            {
                var fs = new FormSubmission();
                fs.form_Submissions = s;
                fs.Form = db.forms.Single(f => f.id == s.form);
                fs.Entity = db.entities.Single(f => f.id == fs.Form.entity);
                fs.form_Status = db.form_status.Single(f => f.id == s.status);
                try
                {
                    fs.form_Submission_Versions = db.form_submission_versions.Where(f => f.form_submission == s.id).OrderByDescending(f => f.version).First();
                }
                catch (Exception e)
                {

                }
                fs.FormSet = new FormSet();
                fs.FormSet.FormSubmission = fs;
                fs.FormSet.Entity = fs.Entity;
                fs.Creator = db.users.Single(f => f.id == fs.form_Submissions.creator);
                model.Submission = fs;
                foreach (var f in db.forms.Where(ff => ff.form1 == fs.Form.id && ff.is_deleted == false))
                {
                    var formItem = new FormSetItem();
                    formItem.entity = fs.Entity;
                    formItem.Form = f;
                    Helper.SystemLog("FormsController", "Form Section Found: " + f.name, "Info", sessions);

                    foreach (var ff in db.forms.Where(x => x.form1 == f.id && x.is_deleted == false))
                    {
                        Helper.SystemLog("FormsController", "Form Section Form: " + ff.name, "Info", sessions);
                        Helper.SystemLog("FormsController", "Module Page: " + ff.module_page.ToString(), "Info", sessions);
                        var mp = db.module_pages.Single(f => f.id == ff.module_page);
                        mp.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                        var formSection = new FormSection();
                        formSection.FormSectionPage = mp;
                        try
                        {
                            formSection.FormSectionData = db.form_submission_data.First(f => f.submission_version == model.Submission.form_Submission_Versions.id && f.form_module == mp.module_id);
                            Helper.SystemLog("FormsController", "FormSectionData: " + Newtonsoft.Json.JsonConvert.SerializeObject(formSection.FormSectionData), "Info", sessions);
                            var dataset = DatabaseHelp.GetModuleData(mp.module, formSection.FormSectionData.data.ToString());
                            if (dataset != null)
                            {
                                if (dataset.Rows.Count != 0)
                                {
                                    var rows = dataset.Rows;
                                    formSection.FormDataRow = rows[0];
                                }
                            }
                            formSection.init();
                            formItem.FormSections.Add(formSection);
                        }
                        catch (Exception e)
                        {
                            Helper.SystemLog("FormsController", "FormSectionData: Nothing Found", "Error", sessions);
                            Helper.SystemLog("FormsController", e.Message, "Error", sessions);
                        }

                        //mp.module.data_source = "";

                    }
                    model.Submission.FormSet.FormList.Add(formItem);
                    model.Submission.FormSet.init();

                }


                model.Submissions.Add(fs);

            }



            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
            model.Entity = Entity;
            model.Db = db;
            model.ReturnUrl = Url.Action("MyApplications", "Forms");
            //model.Module = db.modules.Single(f => f.slug == name);
            //model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            // model.Title = model.Page.name + " - " + model.Module.name;
            // model.DataTable = DatabaseHelp.GetModuleDataWhereHtml(model.Module, "");
            return View(model);
        }

        public ActionResult MyForms()
        {
            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return Redirect("/identity/Account/Login?ReturnUrl=/Forms/MyForms");

            }
            db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                }
            }

            model.Submissions = new List<FormSubmission>();

            var forms = db.forms.Where(f => f.entity == Entity.id && f.type == 2).ToList();


            //var forms = Helper.GetQueryDataTable("SELECT * FROM forms WHERE entity = " + Entity.id.ToString() + " AND type = 2");
            foreach (var f in forms)
            {
                var fdp = new FormDesignPack();
                fdp.FormSet = f;
                fdp.Entity = Entity;
                if (f.forms != null)
                {
                    foreach (var ff in db.forms.Where(fff => fff.form1 == f.id).ToList())
                    {

                        
                        var ffset = ff;
                        if (ffset != null)
                        {
                            var ffDset = new FormSetDesignPack();
                            ffDset.Form = ffset;
                            if (ffDset.Form.form_modules != null)
                            {
                                foreach (var fm in ffDset.Form.form_modules.Split(","))
                                {
                                    var mid = Guid.Parse(fm);
                                    if(mid != Guid.Empty)
                                    {
                                        var mp = db.module_pages.Single(f => f.id == mid);
                                        ffDset.Modules.Add(mp);
                                    }
                                }
                            }
                            fdp.Forms.Add(ffDset);
                        }
                    }
                }

                model.Forms.Add(fdp);

            }


           
            model.Session = sessions;
            model.Form = null;
            model.AppUser = AppUser;
            model.Entity = Entity;
            model.Db = db;
            model.ReturnUrl = Url.Action("MyForms", "Forms");
            return View(model);
        }

        public ActionResult FormDesign(Guid id)
        {
            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));
            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                if (id != null)
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Forms/FormDesign/?id=" + id);
                }
                else
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Forms");
                }

            }
            db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                }
            }
            model.Submissions = new List<FormSubmission>();
            var forms = db.forms.Where(f => f.id == id && f.is_deleted == false).ToList();
            foreach (var f in forms)
            {
                var fdp = new FormDesignPack();
                fdp.FormSet = f;
                fdp.Entity = db.entities.Single(ff => ff.id == f.entity );
                foreach (var ff in db.forms.Where(fff => fff.form1 == f.id && fff.is_deleted == false).ToList())
                {

                    var ffDset = new FormSetDesignPack();
                    ffDset.Form = ff;

                    foreach (var fff in db.forms.Where(ffff => ffff.form1 == ff.id && ffff.is_deleted == false).ToList())
                    {
                        if (fff.module_page != Guid.Empty)
                        {
                            var mp = db.module_pages.Single(x => x.id == fff.module_page);
                            mp.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                            ffDset.Modules.Add(mp);
                        }
                        if (fff.return_form != null)
                        {
                            var mp = db.return_forms.Single(x => x.id == fff.return_form);
                            ffDset.ReturnForms.Add(mp);
                        }



                    }
                    fdp.Forms.Add(ffDset);
                }

                model.FormDesignPack=fdp;

                model.FormModules = new Dictionary<string, module>();

                foreach (var fp in model.FormDesignPack.Forms)
                {
                    foreach (var p in fp.Modules)
                    {
                        try
                        {
                            p.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                            model.FormModules.Add(p.module_id.ToString(), p.module);
                        }
                        catch (Exception ex) { }
                       
                    }
                }

            }



			

			model.Session = sessions;
            model.Form = new Dictionary<string, string>(); ;
            model.AppUser = AppUser;
            model.Entity = Entity;
            model.Db = db;
            model.FormItem = model.FormDesignPack.FormSet;
            model.ReturnUrl = Url.Action("FormDesign", "Forms" , new{ id = id });
			var pageAdd = db.modules.Single(f => f.database_table == "modules").module_pages.First(f => f.page_type_id == 1);
			pageAdd.module.data_source = Helper.GetDataSessionConnectionString(sessions);
            var hiddens = new List<FormValue>();
            hiddens.Add(new FormValue("module_type_id","2"));
            hiddens.Add(new FormValue("unique_type","1"));
            hiddens.Add(new FormValue("system_component","1"));
            hiddens.Add(new FormValue("data_source",""));
			ViewBag.AddModule = BSAB_RegulatGen.BuilderHelper.ModalFormHtml(pageAdd, "Create New Module", "AddModule", model.Form, model.Session, "AddModule", model.ReturnUrl, "Create New Module", "icon-add", "btn btn-primary", null, hiddens, null, false, false, true, false, "/PostAjax/",false, false, 1, "lg",false);

			return View(model);
        }

        public ActionResult Info(string id, string tab)
        {
            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                if (id != null)
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Forms/Info/?id=" + id);
                }
                else
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Forms");
                }

            }
            db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                    model.Entity = Entity;
                }
            }
            model.Session = sessions;
            model.AppUser = AppUser;
			model.Db = db;
            model.ReturnUrl = Url.Action("Info", "Forms");
            model.Module = db.modules.Single(f => f.slug == "forms");
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);
            model.Id = id;   
            var formID = Guid.Parse(id.ToString());
            model.FormItem = db.forms.Single(f => f.id == formID); 
            model.FormDataRow = DatabaseHelp.GetModuleDataRow(model.Module, formID.ToString());

            var fdp = new FormDesignPack();
           fdp.Entity = db.entities.Single(ff => ff.id == model.FormItem.entity);
            foreach (var ff in db.forms.Where(fff => fff.form1 == formID && fff.is_deleted == false).ToList())
            {

                var ffDset = new FormSetDesignPack();
                ffDset.Form = ff;

                foreach (var fff in db.forms.Where(ffff => ffff.form1 == ff.id && ffff.is_deleted == false).ToList())
                {
                    if (fff.module_page != Guid.Empty)
                    {
                        var mp = db.module_pages.Single(x => x.id == fff.module_page);
                        mp.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                        ffDset.Modules.Add(mp);
                    }
                    if (fff.return_form != null)
                    {
                        var mp = db.return_forms.Single(x => x.id == fff.return_form);
                        ffDset.ReturnForms.Add(mp);
                    }



                }
                fdp.Forms.Add(ffDset);
            }

            model.FormDesignPack = fdp;



            return View(model);
        }


        public ActionResult FormSet(string id, int submission)
        {
            

            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var ss in HttpContext.Session.Keys)
            {
                sessions.Add(ss, HttpContext.Session.GetString(ss));

            }
            if (!sessions.ContainsKey("ConnectionString"))
            {
                if (id != null)
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Forms/FormSet/?id=" + id);
                }
                else
                {
                    return Redirect("/identity/Account/Login?ReturnUrl=/Forms");
                }

            }
            db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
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
            var currentEntity = Convert.ToInt32(HttpContext.Session.GetString("CURRENT_USER_PROFILE_ID"));
            if (currentEntity != 0)
            {
                var userProfile = db.user_profiles.Single(f => f.id == currentEntity);
                if (userProfile.entity != null)
                {
                    Entity = db.entities.Single(f => f.id == userProfile.entity);
                }
            }
            var s = db.form_submissions.Single(f => f.id == submission);
            var fs = new FormSubmission();
            fs.form_Submissions = s;
            fs.Form = db.forms.Single(f => f.id == s.form);
            Helper.SystemLog("FormsController", "FormSet Found: " + fs.Form, "Info", sessions);
            fs.Entity = db.entities.Single(f => f.id == fs.Form.entity);
            fs.form_Status = db.form_status.Single(f => f.id == s.status);

            fs.ApprovalPage = db.module_pages.First(f => f.name == "Form Approval");
            fs.ApprovalPage.module.data_source = Helper.GetDataSessionConnectionString(sessions);
            try
            {
                fs.form_Submission_Versions = db.form_submission_versions.Where(f => f.form_submission == s.id).OrderByDescending(f => f.version).First();
                fs.ApprovalData = DatabaseHelp.GetQueryDataRow("SELECT * FROM " + fs.ApprovalPage.module.database_table + " WHERE id = '" + fs.form_Submission_Versions.id.ToString() + "'", Helper.GetDataSessionConnectionString(sessions), sessions);
            }
            catch (Exception e)
            {

            }

            model.Module = db.modules.Single(f => f.slug == "forms");
            model.Module.data_source = Helper.GetDataSessionConnectionString(sessions);



            FormSet formSet = new FormSet();
            formSet.FormSubmission = fs;
            formSet.Entity = fs.Entity;
            formSet.Form = fs.Form;
            model.FormDataRow = DatabaseHelp.GetModuleDataRow(model.Module, fs.Form.id.ToString());
            fs.FormSet = formSet;
            fs.Creator = db.users.Single(f => f.id == fs.form_Submissions.creator);
            model.Submission = fs;


            
            foreach (var f in db.forms.Where(ff => ff.form1 == fs.Form.id && ff.is_deleted == false))
            {
                var formItem = new FormSetItem();
                formItem.entity = fs.Entity;
                formItem.Form = f;
                Helper.SystemLog("FormsController", "Form Section Found: " + f.name, "Info", sessions);

                foreach (var ff in db.forms.Where(x => x.form1 == f.id && x.is_deleted == false))
                {
                    Helper.SystemLog("FormsController", "Form Section Form: " + ff.name, "Info", sessions);
                    Helper.SystemLog("FormsController", "Module Page: " + ff.module_page.ToString(), "Info", sessions);
                    var mp = db.module_pages.Single(f => f.id == ff.module_page);
                    mp.module.data_source = Helper.GetDataSessionConnectionString(sessions);
                    var formSection = new FormSection();
                    formSection.FormSectionPage = mp;
                    formSection.FormSectionForm = ff;
                    try
                    {
                        formSection.FormSectionData = db.form_submission_data.First(f => f.submission_version == model.Submission.form_Submission_Versions.id && f.form_module == mp.module_id);
                        Helper.SystemLog("FormsController", "FormSectionData: " + Newtonsoft.Json.JsonConvert.SerializeObject(formSection.FormSectionData), "Info", sessions);
                        var dataset = DatabaseHelp.GetModuleData(mp.module, formSection.FormSectionData.data.ToString());
                        mp.module.data_source = null;
                        if (dataset != null)
                        {
                            if (dataset.Rows.Count != 0)
                            {
                                var rows = dataset.Rows;
                                formSection.FormDataRow = rows[0];
                            }
                        }
                        formSection.init();
                        formItem.FormSections.Add(formSection);
                    }
                    catch (Exception e)
                    {
                        Helper.SystemLog("FormsController", "FormSectionData: Nothing Found", "Error", sessions);
                        Helper.SystemLog("FormsController", e.Message, "Error", sessions);
                    }

                    //mp.module.data_source = "";
                    
                }
                model.Submission.FormSet.FormList.Add(formItem);
                model.Submission.FormSet.init();
                Helper.ExecuteQuery("UPDATE form_submissions SET status = '" + model.Submission.FormSet.FormSubmission.form_Submissions.status + "' WHERE id = '"+ model.Submission.FormSet.FormSubmission .form_Submissions.id.ToString()+ "'", Helper.GetDataSessionConnectionString(sessions), sessions);
                
            }
            //db.SaveChanges();
            model.FormModules = new Dictionary<string, module>();
            foreach (var fl in model.Submission.FormSet.FormList)
            {
                foreach (var l in fl.FormSections)
                {
                    try
                    {
                        model.FormModules.Add(l.FormSectionPage.module.id.ToString(), l.FormSectionPage.module);
                    }catch(Exception ex) { }
                }
            }
            model.Submission.form_Submissions = db.form_submissions.Single(f => f.id == model.Submission.form_Submissions.id);
            model.Submission.form_Status = db.form_status.Single(f => f.id == model.Submission.form_Submissions.status);
            model.Session = sessions;
            model.AppUser = AppUser;
            model.Entity = Entity;
            model.Db = db;
            model.ReturnUrl = Url.Action("FormSet", "Forms", new { submission = submission });
            
            model.Id = id;
            var formID = Guid.Parse(id.ToString());
            model.FormItem = db.forms.Single(f => f.id == formID);
            model.Entity = db.entities.Single(f => f.id == model.FormItem.entity);

            return View(model);
        }
    
    
    
    }
}
