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
			var values = new Dictionary<string, string>();
			var filters = new List<Dictionary<string, string>>();

			foreach (var item in data)
			{
				if (item.Key == "filters")
				{
					foreach (var filterElement in item.Value.EnumerateArray())
					{
						var filterDict = new Dictionary<string, string>();
						foreach (var prop in filterElement.EnumerateObject())
						{
							filterDict.Add(prop.Name, prop.Value.ToString());
						}
						filters.Add(filterDict);
					}
				}
				else
				{
					values.Add(item.Key, item.Value.ToString());
				}
			}

			var response = ApiHelper.Execute(values, filters);
			Response.Headers.Add("Content-Type", "application/json");
			return Ok(response);
		}
	}
}
