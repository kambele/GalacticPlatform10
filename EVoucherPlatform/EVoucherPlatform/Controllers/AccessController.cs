using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ThePlatformCore.Models;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ThePlatformCore.ViewModel;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ThePlatformCore.Controllers
{
    public class AccessController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public BSABEntities db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }
        public BSAB_RegulatGen.entity Entity { get; set; }
        public AccessController(ILogger<HomeController> logger)
        {
            _logger = logger;
           
        }

        [HttpGet]
        public IActionResult SelectApp()
        {
            
            return View();
        }
        [HttpGet]
        public IActionResult SetProfile(int profileID)
        {
            

            if (profileID != 0)
            {
                var profile = db.user_profiles.Single(f => f.id == profileID);

                if (profile != null)
                {
                    HttpContext.Session.SetString("CURRENT_USER_PROFILE_ID", profile.id.ToString());
                    if (profile.entity != null)
                    {
						HttpContext.Session.SetString("CURRENT_USER_ENTITY_ID", profile.entity.ToString());
					}


                    var returnUrl = HttpContext.Session.GetString("ReturnUrl");
                    if (returnUrl != null && returnUrl != "/Account/SelecProfile")
                    {
                        
                        if (profile.profile_completed == true)
                        {
                            return LocalRedirect(returnUrl);
                        }
                        else
                        {
                            return LocalRedirect("~/Account/Profile");
                        }
                        
                    }
                    else
                    {
                        return Redirect("/LandingPage");
                    }

                }
                else
                {
                    return Redirect("~/Error/NotFound");
                }

            }
            else
            {
                return Redirect("~/Error/NotFound");
            }



            
            
        }


        public IActionResult Profile(int profileID)
		{


			AccountViewModel model = new AccountViewModel();
			Dictionary<string, object> sessions = new Dictionary<string, object>();
			foreach (var s in HttpContext.Session.Keys)
			{
				sessions.Add(s, HttpContext.Session.GetString(s));

			}
			
			model.Id = sessions["CURRENT_USER_ENTITY_ID"].ToString();
			model.Module = db.modules.Single(f => f.slug == "entities");
			model.Page = model.Module.module_pages.Where(f => f.page_type_id == 2).First();
			
			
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
			model.Session = sessions;
			model.AppUser = AppUser;
			model.Db = db;
			model.ReturnUrl = Url.Action("Profile", "Account");
			//model.ReturnUrl = "";
			return View(model);

		}



    }
}