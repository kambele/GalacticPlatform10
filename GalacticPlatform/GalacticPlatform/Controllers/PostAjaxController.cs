using BSAB_RegulatGen;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Antiforgery;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Newtonsoft.Json;
using System.Data.Entity.Validation;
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
        public BSABEntities systemDb { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public UserManager<IdentityUser> userManager { get; set; }
        SignInManager<IdentityUser> SignInManager { get; set; }

        public PostAjaxController(ILogger<HomeController> logger, UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _SignInManager) {
            _logger = logger;
            userManager = _userManager;
            SignInManager = _SignInManager; 
            
            var User = SignInManager.Context.User;

           
        }

        private static string GetUploadContentType(IFormFile upload)
        {
            var contentType = upload?.ContentType?.Trim();
            if (string.IsNullOrWhiteSpace(contentType))
            {
                return "application/octet-stream";
            }

            if (contentType.Length <= 50)
            {
                return contentType;
            }

            var extension = Path.GetExtension(upload.FileName)?.ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/word",
                ".docx" => "application/word",
                ".xls" => "application/excel",
                ".xlsx" => "application/excel",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }

        private void SaveFileChanges(Dictionary<string, object> sessions)
        {
            try
            {
                db.SaveChanges();
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var entityValidationError in ex.EntityValidationErrors)
                {
                    foreach (var validationError in entityValidationError.ValidationErrors)
                    {
                        Helper.SystemLog(
                            "PostAjaxController",
                            $"{entityValidationError.Entry.Entity.GetType().Name}.{validationError.PropertyName}: {validationError.ErrorMessage}",
                            "Error",
                            sessions);
                    }
                }

                throw;
            }
        }

        [HttpPost]
        public async Task<ActionResult> Post(IFormCollection collection)
        {

            var ApiReponse = new ResponseAPI();
            string return_url = "";
            var workboardRequest = Request.Headers["X-Galactic-Workboard"] == "1";
            var changed = false;
            Dictionary<string, object> sessions = new Dictionary<string, object>();
            foreach (var s in HttpContext.Session.Keys)
            {
                sessions.Add(s, HttpContext.Session.GetString(s));

            }
            try
            {
                Dictionary<string, string> values = new Dictionary<string, string>();
                Dictionary<string, IFormFile> files = new Dictionary<string, IFormFile>();
                Guid pageId = Guid.Empty;
                string dataId = "";
                string prefix = "";
                string slug = "";

                
               
                foreach (var i in collection)
                {
                    
                    if (i.Key == "page_id")
                    {
                        pageId = Guid.Parse( i.Value.ToString());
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
                    if (i.Key == "slug")
                    {
                        slug = i.Value.ToString();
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

                Helper.SystemLog("PostAjax:Data", JsonConvert.SerializeObject(values), "Info", sessions);
                var excludes = new List<string>();
                excludes.Add("modules");
                excludes.Add("module_items");
                excludes.Add("module_page_items");
                excludes.Add("module_pages");


                



                db = new BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
                systemDb = new BSABEntities();
                AppUser = db.users.Single(f => f.username == User.Identity.Name);
                if (sessions.ContainsKey("CURRENT_USER_ID"))
                {
                    sessions["CURRENT_USER_ID"] = AppUser.id;
                }
                else
                {
                    sessions.Add("CURRENT_USER_ID", AppUser.id);
                }
                if (sessions.ContainsKey("REMOTE_AGENT"))
                {
                    sessions["REMOTE_AGENT"] = Request.Headers.UserAgent.ToString();
                }
                else
                {
                    sessions.Add("REMOTE_AGENT", Request.Headers.UserAgent.ToString());
                }
                if (sessions.ContainsKey("REMOTE_IP_ADDRESS"))
                {

                    sessions["REMOTE_IP_ADDRESS"] = Request.HttpContext.Connection.RemoteIpAddress.AddressFamily;
                }
                else
                {
                    sessions.Add("REMOTE_IP_ADDRESS", Request.HttpContext.Connection.RemoteIpAddress.AddressFamily);
                }
                if (sessions.ContainsKey("SESSION_ID"))
                {

                    sessions["SESSION_ID"] = Request.HttpContext.Session.Id;
                }
                else
                {
                    sessions.Add("SESSION_ID", Request.HttpContext.Session.Id);
                }


                if (pageId != Guid.Empty )
                {
                    module_pages page = null;

                    if (slug != null)
                    {
                        try
                        {
                            var mm = db.modules.Single(m => m.slug == slug);
                            if (excludes.Contains(slug))
                            {
                                page = systemDb.module_pages.Single(f => f.id == pageId);
                            }
                            else
                            {
                                if (mm.module_type_id == 1)
                                {
                                    page = systemDb.module_pages.Single(f => f.id == pageId);
                                }
                                else
                                {
                                    page = db.module_pages.Single(f => f.id == pageId);
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            page = db.module_pages.Single(f => f.id == pageId);
                        }
                        
                    }
                    else
                    {
                        page = db.module_pages.Single(f => f.id == pageId);
                    }

                    if (page != null)
                    {

                        Profile? setupProfile = null;
                        if (page.module.slug == "entities" &&
                            page.name is EntityProfileSession.IndividualSetupPage or EntityProfileSession.CompanySetupPage)
                        {
                            if (User.Identity?.IsAuthenticated != true) return Unauthorized();
                            try
                            {
                                await HttpContext.RequestServices.GetRequiredService<IAntiforgery>()
                                    .ValidateRequestAsync(HttpContext);
                            }
                            catch (AntiforgeryValidationException)
                            {
                                return BadRequest("Reload the profile setup form and try again.");
                            }

                            setupProfile = EntityProfileSession.FindCurrent(db, AppUser, HttpContext.Session);
                            if (setupProfile == null || !long.TryParse(dataId, out var entityId) ||
                                entityId != setupProfile.Entity.id || page.page_type_id != 2)
                                return Forbid();
                        }

                        page.module.data_source = Helper.GetDataSessionConnectionString(sessions);

                        if (page.page_type_id == 1)
                        {

                            


                            var id = Helper.CreateModulePageDataAPI(page, "", prefix, values, sessions, values, Helper.GetSessionConnectionString(sessions),db, true, true);





                            foreach (module_page_items i in page.module_page_items.Where(f => f.is_show == true && (f.control_types.name == "FILE-UPLOAD" || f.control_types.name == "IMAGE")))
                            {
								//Helper.SystemLog("ActionResult", "Checking for Image: " + i.module_items.name + " ("+ i.module_items.database_column + ")", "Info", sessions);
								try
								{
									foreach (var f in HttpContext.Request.Form.Files)
									{
										//Helper.SystemLog("ActionResult", "File found: " + f.Name, "Info", sessions);

										if (f.Name.Replace(prefix, "") == i.module_items.database_column)
                                        {
											Helper.SystemLog("ActionResult", "File Item found: >>" + i.module_items.name + " (" + i.module_items.database_column + ")", "Info", sessions);

											using (var memoryStream = new MemoryStream())
											{
												f.CopyTo(memoryStream);

												//Convert the View 
												var file = new file()
												{
													filename = f.FileName,
													content = memoryStream.ToArray(),

													content_type = GetUploadContentType(f),

													content_length = f.Length.ToString(),

													module = page.module.id,

													data = Convert.ToInt32(id),

													is_deleted = false,

													date_created = DateTime.Now,

													date_uploaded = DateTime.Now,

                                                    is_sync = true



												};
												db.files.Add(file);

													SaveFileChanges(sessions);

                                                Helper.ExecuteQuery("UPDATE [" + page.module.database_table + "] SET [" + i.module_items.database_column + "] = '" + file.id.ToString() + "' WHERE id = '" + id + "'", Helper.GetDataSessionConnectionString(sessions));
											}
										}
										
									}
								}
								catch (Exception ex)
								{
									Helper.SystemLog("ActionResult", ex.Message, "Error", sessions);
									Helper.SystemLog("ActionResult", ex.StackTrace, "Error", sessions);
                                    if (ex.InnerException != null)
                                    {
										Helper.SystemLog("ActionResult", ex.InnerException.Message, "Error", sessions);
									}
									if (ex.Data != null)
									{
										Helper.SystemLog("ActionResult", Newtonsoft.Json.JsonConvert.SerializeObject(ex.Data), "Error", sessions);
									}
									//Helper.SystemLog("ActionResult", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", sessions);
								}
							}

                            Helper.SystemLog("CreateModulePageDataAPI:id", id, "Info", sessions);
                            changed = (long.TryParse(id, out var newId) && newId > 0) ||
                                (Guid.TryParse(id, out var newGuid) && newGuid != Guid.Empty);
                            if (collection.ContainsKey("return_url") && collection["return_url"] != "")
                            {
                                ApiReponse.message = collection["return_url"].ToString().Replace("[id]", Helper.Getbase64Url(page.module, id));
                            }
                            else
                            {
                                ApiReponse.message = "/Module/Details/?id=" + Helper.Getbase64Url(page.module.id.ToString(), id);
                            }
                        }
                        if (page.page_type_id == 2 || page.page_type_id == 5 || page.page_type_id == 3)
                        {

                            try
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

                                            content_type = GetUploadContentType(f),

                                            content_length = f.Length.ToString(),

                                            module = page.module.id,

                                            data = Convert.ToInt32(dataId),

                                            is_deleted = false,

                                            date_created = DateTime.Now,

                                            date_uploaded = DateTime.Now,

                                            is_sync = true



                                        };
                                        db.files.Add(file);

                                        SaveFileChanges(sessions);

                                        values.Add(f.Name, file.id.ToString());
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Helper.SystemLog("ActionResult", ex.Message, "Error", sessions);
                                //Helper.SystemLog("ActionResult", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", sessions);
                            }
                            
                            var id = Helper.UpdateModulePageDataAPI(page, dataId, prefix, values, sessions, Helper.GetSessionConnectionString(sessions));
                            changed = id == "Okay";
                            if (setupProfile != null)
                            {
                                if (id != "Okay") return UnprocessableEntity("The entity profile could not be saved.");
                                setupProfile.UserProfile.profile_completed = true;
                                if (setupProfile.Entity.account_status == "Pending Onboarding")
                                    setupProfile.Entity.account_status = "Active";
                                db.SaveChanges();
                            }
                            if (id != "Okay")
                            {
                                _logger.LogInformation("Update Error: " + id);
                                Helper.SystemLog("ActionResult", Newtonsoft.Json.JsonConvert.SerializeObject(values), "Error", sessions);
                                Helper.SystemLog("ActionResult", id, "Error", sessions);
                            }
                            else
                            {
                                Helper.SystemLog("ActionResult", id, "Error", sessions);
                            }
                            ApiReponse.message = collection["return_url"].ToString().Replace("[id]", Helper.Getbase64Url(page.module, id));
                            ApiReponse.data = id;
                        }

                        ApiReponse.status = "success";


                    }
                    else
                    {
                        ApiReponse.status = "error";
                        ApiReponse.message = "Object not found";
                        ApiReponse.data = null;
                        Helper.SystemLog("PostAjaxController", Newtonsoft.Json.JsonConvert.SerializeObject(ApiReponse), "Info", sessions);
                    }
                }
                else
                {
                    ApiReponse.status = "error";
                    ApiReponse.message = "Object not provided";
                    ApiReponse.data = null;
                    Helper.SystemLog("PostAjaxController", Newtonsoft.Json.JsonConvert.SerializeObject(ApiReponse), "Info", sessions);
                }


            }
            catch (Exception ex) {
                ApiReponse.status = "error";
                ApiReponse.message = ex.Message;
                ApiReponse.data = ex;
                Helper.SystemLog("PostAjaxController", Newtonsoft.Json.JsonConvert.SerializeObject(ApiReponse), "Info", sessions);

            }


            if (workboardRequest)
            {
                if (ApiReponse.status != "success" || !changed)
                    return UnprocessableEntity("The work item change could not be saved.");
                Response.Headers["X-Galactic-Workboard-Updated"] = "1";
            }
            if(ApiReponse.status == "success")
            {

                return Ok(ApiReponse.message   );

            }
            else
            {
                return Ok(ApiReponse);
            }


        }
    }
}
