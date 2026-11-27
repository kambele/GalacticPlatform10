using BSAB_Regulat;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Imaging;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ThePlatformCore.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PostAjaxController : ControllerBase
    {
        private readonly ILogger<HomeController> _logger;
        public BSABEntities db { get; set; }
        public BSAB_Regulat.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }

        public PostAjaxController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager) {
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager; 
            
            var User = SignInManager.Context.User;

           
        }

        [HttpPost]
        public ActionResult Post(IFormCollection collection)
        {

            var ApiReponse = new ResponseAPI();
            string return_url = "";
            try
            {
                Dictionary<string, string> values = new Dictionary<string, string>();
                Dictionary<string, IFormFile> files = new Dictionary<string, IFormFile>();
                int pageId = 0;
                string dataId = "";
                string prefix = "";

                
               
                foreach (var i in collection)
                {
                    
                    if (i.Key == "page_id")
                    {
                        pageId = Convert.ToInt32( i.Value.ToString());
                    }
                    if (i.Key == "data_id")
                    {
                        dataId = i.Value.ToString();
                    }
                    if (i.Key == "prefix")
                    {
                        prefix = i.Value.ToString();
                    }
                    if (i.Key == "return_url")
                    {
                        return_url = i.Value.ToString();
                    }

                }
                foreach (var i in collection)
                {
                    if (i.Key.Contains("[]"))
                    {
                        if (values.ContainsKey(i.Key))
                        {
                            values[i.Key] = values[i.Key] +","+ i.Value.ToString();
                        }
                        else
                        {
                            values.Add(i.Key, i.Value.ToString());
                        }
                    }
                    else
                    {
                        values.Add(i.Key, i.Value.ToString());
                    }
                    
                }

                


                Dictionary<string, object> sessions = new Dictionary<string, object>();
                foreach (var s in HttpContext.Session.Keys)
                {
                    sessions.Add(s, HttpContext.Session.GetString(s));

                }
                db = new BSABEntities(BSAB_Regulat.Helper.GetSessionConnectionString(sessions));
                AppUser = db.users.Single(f => f.username == User.Identity.Name);
                if (sessions.ContainsKey("CURRENT_USER_ID"))
                {
                    sessions["CURRENT_USER_ID"] = AppUser.id;
                }
                else
                {
                    sessions.Add("CURRENT_USER_ID", AppUser.id);
                }

                if (pageId > 0 )
                {
                    var page = db.module_pages.SingleOrDefault(f => f.id == pageId);
                    
                    if (page != null)
                    {

                        page.module.data_source = Helper.GetDataSessionConnectionString(sessions);

                        if (page.page_type_id == 1)
                        {
                            var id = Helper.CreateModulePageDataAPI(page, "", prefix, values, sessions, values, Helper.GetSessionConnectionString(sessions));
                           
                            if (collection.ContainsKey("return_url") && collection["return_url"] != "")
                            {
                                ApiReponse.message = collection["return_url"];
                            }
                            else
                            {
                                ApiReponse.message = "/Module/Details/?id=" + Helper.Getbase64Url(page.module.id.ToString(), id);
                            }
                        }
                        if (page.page_type_id == 2 || page.page_type_id == 5 || page.page_type_id == 3)
                        {
                            foreach (var f in HttpContext.Request.Form.Files)
                            {
                                using (var memoryStream = new MemoryStream())
                                {
                                    f.CopyTo(memoryStream);

                                    //Convert the View 
                                    var file = new file()
                                    {
                                        filename = f.FileName,
                                        content = memoryStream.ToArray(),

                                        content_type = f.ContentType,

                                        content_length = f.Length.ToString(),

                                        module = page.module.id,

                                        data = Convert.ToInt32(dataId)
    
                                };
                                    db.files.Add(file);

                                    db.SaveChanges();

                                    values.Add(f.Name, file.id.ToString());
                                }
                            }
                            var id = Helper.UpdateModulePageDataAPI(page, dataId, prefix, values, sessions, Helper.GetSessionConnectionString(sessions));
                            //ApiReponse.message = id;
                           ApiReponse.message = collection["return_url"];
                            ApiReponse.data = id;
                        }

                        ApiReponse.status = "success";


                    }
                    else
                    {
                        ApiReponse.status = "error";
                        ApiReponse.message = "Object not found";
                        ApiReponse.data = null;
                    }
                }
                else
                {
                    ApiReponse.status = "error";
                    ApiReponse.message = "Object not provided";
                    ApiReponse.data = null;
                }


            }
            catch (Exception ex) {
                ApiReponse.status = "error";
                ApiReponse.message = ex.Message;
                ApiReponse.data = ex;

            
            }


            if(ApiReponse.status == "success")
            {

                return Ok(ApiReponse.message   );

            }
            else
            {
                return Ok(ApiReponse.status);
            }


        }
    }
}
