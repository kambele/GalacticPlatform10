using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System.Data;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ThePlatformCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        public BSABEntities db { get; set; }

        public MenuController() { 
            db = new BSABEntities();
        }

        [HttpPost]
        public IActionResult ActionPost([FromBody] JsonElement value)
        {
            ResponseAPI resp = new ResponseAPI();
            try
            {
                Dictionary<string, string> values1 = new Dictionary<string, string>();
                string ActionName = "";
                string dataID = "";
                string prefix = "";
                foreach (var i in value.EnumerateObject())
                {
                    values1.Add(i.Name, i.Value.ToString());

                    if (i.Name == "actionName")
                    {
                        ActionName = i.Value.ToString();
                    }
                    if (i.Name == "dataID")
                    {
                        dataID = i.Value.ToString();
                    }
                    if (i.Name == "prefix")
                    {
                        prefix = i.Value.ToString();
                    }
                }

                bool okay = false;

                if (ActionName == "AddAppMenu") {
                    okay = true;
                    resp.message = "App Menu Created";
                    resp.status = "success";
                    resp.data = value;

                }

                if (okay)
                {
                    return Ok(resp);
                }
                else
                {
                    resp.status = "failed";
                    resp.message = "No Action Specified";
                    resp.data = value;
                    return BadRequest(resp);
                }

            }
            catch (Exception ex)
            {
                resp.message = ex.Message;
                resp.data = ex;
                resp.status = "failed";
                return BadRequest(ex.Message);
            }
            



        }



    }
}
