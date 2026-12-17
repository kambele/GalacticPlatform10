using BSAB_RegulatGen;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Imaging;
using System.Text.Json;
using ThePlatformCore.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ThePlatformCore.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SearchAjaxController : ControllerBase
    {
        private readonly ILogger<HomeController> _logger;
        public BSABEntities db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }

        public SearchAjaxController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager) {
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager; 
            var User = SignInManager.Context.User;
        }

        [HttpPost]
        public ActionResult Post([FromForm] IFormCollection collection)
        {

            var ApiReponse = new ResponseAPI();
            try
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
                    ApiReponse.status = "error";
                    ApiReponse.message = "Your application session has expired. Please select an application and sign in again.";
                    return Unauthorized(ApiReponse);
                }

                db = new BSABEntities(Helper.GetSessionConnectionString(sessions));
                var result = ModuleTextFilter.BuildSearch(Request, sessions, db);
				foreach (var r in result)
				{
					HttpContext.Session.SetString(r.Key, r.Value);
				}
                ApiReponse.data = result;
                ApiReponse.status = "success";
			}
			catch(Exception ex) {
				ApiReponse.status = "error";
                ApiReponse.message = ex.Message;
                ApiReponse.data = ex;
			}
			



			if (ApiReponse.status == "success")
            {

                //if (collection.ContainsKey("return_url"))
                //{
                //    return Ok(collection["return_url"]);
                //}
                //else
                //{
                //    return Ok(ApiReponse.status);
                //}
                return Ok(ApiReponse);
            }
            else if(ApiReponse.status == "error")
            {
                return BadRequest(ApiReponse.message);
            }
            else
            {
                return BadRequest();
            }


        }
    }
}
