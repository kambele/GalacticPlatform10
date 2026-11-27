using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;

namespace PlatformApi.Controllers
{
    public class PlatformController : Controller
    {
        

        // POST: PlatformController/Create
        [HttpPost]
        public ActionResult Post([FromBody] JsonElement value)
        {
            ResponseAPI resp = new ResponseAPI();
            try
            {
                Dictionary<string, string> values1 = new Dictionary<string, string>();
                string sourceType = "";
                string connectionString = "";
                string query = "";
                string prefix = "";
                foreach (var i in value.EnumerateObject())
                {
                    values1.Add(i.Name, i.Value.ToString());

                    if (i.Name == "sourceType")
                    {
                        sourceType = i.Value.ToString();
                    }
                    if (i.Name == "connectionString")
                    {
                        connectionString = i.Value.ToString();
                    }
                    if (i.Name == "query")
                    {
                        query = i.Value.ToString();
                    }
                }

                bool okay = false;

                if (sourceType == "MSSQL")
                {
                    okay = true;
                    try
                    {
                       
                        var data = BSAB_Regulat.Helper.GetQueryDataTable(query, connectionString);

                        if (data != null)
                        {
                            if (data.Rows != null)
                            {
                                if (data.Rows.Count > 0)
                                {
                                    if(data.Rows.Count > 1)
                                    {
                                        var list = new List<Dictionary<string, object> >();
                                        foreach (DataRow row in data.Rows)
                                        {
                                            var dick = new Dictionary<string, object>();
                                            foreach (DataColumn c in data.Columns)
                                            {
                                                dick.Add(c.ColumnName, row[c.ColumnName]);
                                            }

                                            list.Add(dick); 
                                        }
                                        resp.data = list;
                                    }
                                    else
                                    {
                                        foreach (DataRow row in data.Rows)
                                        {
                                            var dick = new Dictionary<string, object>();
                                            foreach (DataColumn c in data.Columns)
                                            {
                                                dick.Add(c.ColumnName, row[c.ColumnName]);
                                            }

                                            resp.data = dick;
                                        }
                                    }
                                }


                                resp.status = "success";
                            }
                        }


                    }
                    catch (Exception e)
                    {
                        resp.status = "failed";
                        resp.message = e.Message;
                        resp.data = e;
                       
                    }
                   

                }

                if (okay)
                {
                    return Ok(resp);
                }
                else
                {
                    resp.status = "failed";
                    resp.message = "Invalid parameter";
                    resp.data = null;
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

public class ResponseAPI
{
    public string status { get; set; }
    public string message { get; set; }
    public object data { get; set; }
}

