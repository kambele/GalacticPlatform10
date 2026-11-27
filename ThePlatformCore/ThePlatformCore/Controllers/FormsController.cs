using BSAB_Regulat;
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
        public BSAB_Regulat.BSABEntities db { get; set; }   
        public BSAB_Regulat.user AppUser { get; set; }
        public BSAB_Regulat.entity Entity { get; set; }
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
            //model.Module = db.modules.Single(f => f.slug == name);
            //model.Page = model.Module.module_pages.FirstOrDefault(f => f.page_type_id == 4);
            // model.Title = model.Page.name + " - " + model.Module.name;
            // model.DataTable = DatabaseHelp.GetModuleDataWhere(model.Module, "");
            return View(model);
        }

        public ActionResult MyApplications()
        {
            FormViewModel model = new FormViewModel();
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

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
            foreach (var s in db.form_submissions.Where(f => f.creator == AppUser.id && f.is_deleted == false))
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
            // model.DataTable = DatabaseHelp.GetModuleDataWhere(model.Module, "");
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
                                    var mid = Convert.ToInt32(fm);
                                    if(mid != 0)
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

            var forms = db.forms.Where(f => f.id == id).ToList();
            foreach (var f in forms)
            {
                var fdp = new FormDesignPack();
                fdp.FormSet = f;
                fdp.Entity = db.entities.Single(ff => ff.id == f.entity ); 
                if (f.forms != null)
                {
                    foreach (var ff in db.forms.Where(fff => fff.form1 == f.id).ToList())
                    {

                        var ffset = ff;
                        if (ffset != null)
                        {
                            var ffDset = new FormSetDesignPack();
                            ffDset.Form = ffset;
                            
                            foreach (var fff in db.forms.Where(ffff => ffff.form1 == ff.id).ToList())
                            {
                                if (fff.module_page != null)
                                {
                                    if (fff.module_page > 0)
                                    {
                                        var mp = db.module_pages.Single(x => x.id == fff.module_page);
                                        ffDset.Modules.Add(mp);
                                    }
                                    
                                }
                                if (fff.return_form != null)
                                {
                                    var mp = db.return_forms.Single(x => x.id == fff.return_form);
                                    ffDset.ReturnForms.Add(mp);
                                }
                                
                            }



                            fdp.Forms.Add(ffDset);
                        }
                    }
                }

                model.FormDesignPack=fdp;

                model.FormModules = new Dictionary<string, module>();

                foreach (var fp in model.FormDesignPack.Forms)
                {
                    foreach (var p in fp.Modules)
                    {
                        try
                        {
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
            model.Session = sessions;
            model.AppUser = AppUser;
			model.Entity = Entity;
			model.Db = db;
            model.ReturnUrl = Url.Action("Info", "Forms");
            model.Module = db.modules.Single(f => f.slug == "forms");   
            model.Id = id;   
            var formID = Guid.Parse(id.ToString());
            model.FormItem = db.forms.Single(f => f.id == formID);   
            model.Entity = db.entities.Single(f => f.id == model.FormItem.entity);   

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
            fs.Entity = db.entities.Single(f => f.id == fs.Form.entity);
            fs.form_Status = db.form_status.Single(f => f.id == s.status);
            try
            {
                fs.form_Submission_Versions = db.form_submission_versions.Where(f => f.form_submission == s.id).OrderByDescending(f => f.version).First();
            }
            catch (Exception e)
            {

            }

            

            FormSet formSet = new FormSet();
            formSet.FormSubmission = fs;
            formSet.Entity = fs.Entity;
            formSet.Form = fs.Form;
            fs.FormSet = formSet;
            fs.Creator = db.users.Single(f => f.id == fs.form_Submissions.creator);
            model.Submission = fs;
            foreach (var f in db.forms.Where(ff => ff.form1 == model.Submission.Form.id))
            {
                var ff = f;
                var formItem = new FormSetItem();
                formItem.entity = fs.Entity;
                formItem.Form = ff;
                if (ff.form_modules != null && ff.form_modules != "")
                {
                    foreach (var fm in ff.form_modules.Split(","))
                    {
                        var mpID = Convert.ToInt32(fm);
                        var mp = db.module_pages.Single(f => f.id == mpID);

                        var formSection = new FormSection();
                        formSection.FormSectionPage = mp;
                        try
                        {
                            formSection.FormSectionData = db.form_submission_data.Single(f => f.submission_version == model.Submission.form_Submission_Versions.id && f.form_module == mp.module_id && f.form_module_page == mp.id);

                        }
                        catch (Exception e)
                        {
                            var formSectionData = new form_submission_data();
                            formSectionData.submission_version = model.Submission.form_Submission_Versions.id;
                            formSectionData.form_module = mp.module.id;
                            formSectionData.form_module_page = mp.id;
                            formSectionData.is_deleted = false;
                            formSectionData.date_created = DateTime.Now;
                            db.form_submission_data.Add(formSectionData);
                            
                            formSection.FormSectionData = formSectionData;
                        }



                        var dataset = DatabaseHelp.GetModuleData(mp.module, Convert.ToInt32(formSection.FormSectionData.data));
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
                }

                model.Submission.FormSet.FormList.Add(formItem);
                model.Submission.FormSet.init();
            }
            db.SaveChanges();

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


            model.Session = sessions;
            model.AppUser = AppUser;
            model.Entity = Entity;
            model.Db = db;
            model.ReturnUrl = Url.Action("FormSet", "Forms", new { submission = submission });
            model.Module = db.modules.Single(f => f.slug == "forms");
            model.Id = id;
            var formID = Guid.Parse(id.ToString());
            model.FormItem = db.forms.Single(f => f.id == formID);
            model.Entity = db.entities.Single(f => f.id == model.FormItem.entity);

            return View(model);
        }
    }
}
