using BSAB_Regulat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System.Data;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ThePlatformCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BetController : ControllerBase
    {
        public BSABEntities db { get; set; }

        public BetController() { 
            db = new BSABEntities();
        }



            // POST api/<ApiController>
        [HttpPost]
        public IActionResult PostData([FromBody] JsonElement value)
        {

            var ApiReponse = new ResponseAPI();
            try
            {
               

            }
            catch (Exception ex) {
                ApiReponse.status = "ERROR";
                ApiReponse.message = ex.Message;
                ApiReponse.data = ex.StackTrace;

            
            }


            if(ApiReponse.status == "SUCCESS")
            {
                return Ok(ApiReponse);
            }
            else
            {
                return BadRequest(ApiReponse);
            }


        }
    
    
    
    }
}
