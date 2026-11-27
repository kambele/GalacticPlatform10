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
    public class CoreController : ControllerBase
    {
        public BSABEntities db { get; set; }

        public CoreController() { 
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



            // POST api/<ApiController>
        [HttpPost]
        public IActionResult PostData([FromBody] JsonElement value)
        {

            var ApiReponse = new ResponseAPI();
            try
            {
                Dictionary<string, string> values = new Dictionary<string, string>();
                Dictionary<string, string> values1 = new Dictionary<string, string>();
                string pageId = "";
                int dataId = 0;
                string prefix = "";
                foreach (var i in value.EnumerateObject())
                {
                    values1.Add(i.Name, i.Value.ToString());

                    if (i.Name == "pageName")
                    {
                        pageId =  i.Value.ToString();
                    }
                    if (i.Name == "dataID")
                    {
                        dataId = Convert.ToInt32(i.Value.ToString());
                    }
                    if (i.Name == "prefix")
                    {
                        prefix = i.Value.ToString();
                    }
                }


                if (pageId != "")
                {
                    var page = db.module_pages.First(f => f.name == pageId);

                    if (page != null)
                    {
                        foreach (var v in values1)
                        {
                            foreach (var i in page.module_page_items.Where(f => f.is_show == true))
                            {
                                if (v.Key == i.module_items.database_column)
                                {
                                    values.Add(v.Key, v.Value.ToString());
                                }
                            }
                        }
                        var exclude = new List<string>();
                        exclude.Add("created_by");
                        exclude.Add("date_created");
                        exclude.Add("updated_by");
                        exclude.Add("date_updated");
                        exclude.Add("is_deleted");
                        exclude.Add("is_sync");
                        exclude.Add("note");
                        exclude.Add("child_module");
                        exclude.Add("child_data");
                        exclude.Add("deleted_by");
                        exclude.Add("date_deleted");
                        string id = "";

                        if (page.page_type_id == 1)
                        {
                            id = Helper.CreateModulePageDataPost(page, "", "", values, null, null);
                            try
                            {
                                if (Convert.ToInt32(id) > 0)
                                {
                                    ApiReponse.message = page.name + " = " + id;
                                    ApiReponse.data = id;
                                    ApiReponse.status = "SUCCESS";
                                }
                                else
                                {
                                    ApiReponse.message = "Data create failed";
                                    ApiReponse.status = "FAILED";
                                }
                            }
                            catch(Exception ex) {

                                ApiReponse.message = "Data update failed";
                                ApiReponse.status = "FAILED";
                                ApiReponse.data = id;
                            }
                         

                        }
                        if (page.page_type_id == 2)
                        {
                            id = Helper.UpdateModulePageDataPost(page, dataId.ToString(), "", values, null);
                            try
                            {
                                if (Convert.ToInt32(id) > 0)
                                {
                                    ApiReponse.message = page.name + " = " + id;
                                    ApiReponse.data = id;
                                    ApiReponse.status = "SUCCESS";
                                }
                                else
                                {
                                    ApiReponse.message = "Data update failed";
                                    ApiReponse.status = "FAILED";
                                }
                            }
                            catch (Exception ex) {
                                ApiReponse.message = "Data update failed";
                                ApiReponse.status = "FAILED";
                                ApiReponse.data = id;
                            }
                            

                        }
                        if (page.page_type_id == 3)
                        {
                            id = dataId.ToString();
                            ApiReponse.data = id;
                            ApiReponse.status = "SUCCESS";


                        }
                        if (page.page_type_id == 4)
                        {
                            id = dataId.ToString();
                            ApiReponse.message = page.name;
                            ApiReponse.status = "SUCCESS";
                            var list = new List<Dictionary<string, object>>();
                            
                            var dataList = DatabaseHelp.GetModuleDataWhere(page.module, Helper.ParseQueryHtml(page.module, null, page.where_query, null, null));
                            if (dataList != null)
                            {
                                if (dataList.Rows.Count > 0)
                                {
                                    foreach (DataRow r in dataList.Rows)
                                    {
                                        var dickList = new Dictionary<string, object>();
                                        foreach (DataColumn column in r.Table.Columns)
                                        {
                                            if (exclude.Contains(column.ColumnName) == false)
                                            {
                                                if (r[column.ColumnName] != null)
                                                {
													dickList.Add(column.ColumnName, r[column.ColumnName]);
												}
                                                else
                                                {
													dickList.Add(column.ColumnName, "");
												}

                                                
                                            }

                                        }
                                        list.Add(dickList);
                                    }
                                
                                }
                            }
                            ApiReponse.data = list;





                        }

                        if (page.page_type_id != 4)
                        {
                            var dick = new Dictionary<string, object>();
                            var data = DatabaseHelp.GetModuleData(page.module, Convert.ToInt32(ApiReponse.data));
                            if (data != null)
                            {
                                if (data.Rows.Count > 0)
                                {
                                    var r = data.Rows[0];
                                    foreach (DataColumn column in r.Table.Columns)
                                    {
                                        if (exclude.Contains(column.ColumnName) == false)
                                        {
                                            dick.Add(column.ColumnName, r[column.ColumnName]);
                                        }

                                    }
                                    ApiReponse.status = "SUCCESS";
                                }
                                else
                                {
                                    ApiReponse.status = "FAILED";
                                }
                            }

                            if (ApiReponse.status == "SUCCESS")
                            {
                                ApiReponse.message = page.name + " - " + id;
                                ApiReponse.data = dick;
                            }
                            else
                            {
                                ApiReponse.message = page.module.name + " Record not found";
                                ApiReponse.data = null;
                            }


                        }





                        


                    }
                    else
                    {
                        ApiReponse.status = "ERROR";
                        ApiReponse.message = "Object not provided";
                        ApiReponse.data = null;
                    }
                }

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
