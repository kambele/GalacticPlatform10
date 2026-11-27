using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ThePlatformCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] Dictionary<string, JsonElement> data)
        {
            Dictionary<string, string> values =new Dictionary<string, string>();
            foreach (var item in data)
            {
                values.Add(item.Key, item.Value.ToString());
            }
            var response = ApiHelper.Execute(values);
            Response.Headers.Add("Content-Type", "application/json");
           return Ok(response);
        }
    }
}
