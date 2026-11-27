using BSAB_Regulat;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThePlatformCoreApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlatformCoreController : ControllerBase
    {

        private readonly ILogger<PlatformCoreController> _logger;
        public BSABEntities db { get; set; }

        public PlatformCoreController(ILogger<PlatformCoreController> logger)
        {
            _logger = logger;
            db = new BSABEntities();
        }

    

        [HttpPost(Name = "Post")]
        public ResponseAPI Post([FromBody] JsonElement value)
        {

            var accessTokens = new List<string>();
            accessTokens.Add("rmZ23xJljVOkjEsIeuy8k34cGzb3McEmbSKuB5IpXf1hoYvI5VAxos5kflxXCUbfTgPz4FKG7TUmac04mrZtuumm6mZWtLme3ZbSQ0VG2wmJmRcUEDK8fktDq2bdJTFV65eOJpWzrD6p1yq3gZqSYDfZkht1yEvP4FISDW6GG9AMTrxqpUURK70CfFh1sjFzHfUrfkzg");
            accessTokens.Add("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJzYW1wbGVfdXNlciIsIm5hbWUiOiJTYW1wbGUgVXNlciIsImlhdCI6MTc3OTc2MDAwMCwiZXhwIjoxNzc5NzYzNjAwLCJzY29wZSI6InJlYWQ6c2FtcGxlIn0");
            var accessGranted = false;
            foreach (var i in value.EnumerateObject())
            {
                if (i.Name == "accessToken") {
                    if (accessTokens.Contains(i.Value.ToString()))
                    {
                        accessGranted = true;
                    }
                }
            }

				ResponseAPI resp = new ResponseAPI();

            if (accessGranted)
            {
				try
				{
					Dictionary<string, string> values1 = new Dictionary<string, string>();
					string sourceType = "";
					string connectionString = "";
					string query = "";
					string prefix = "";
					string pageId = "";
					string dataId = "";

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
						if (i.Name == "pageName")
						{
							pageId = i.Value.ToString();
						}
						if (i.Name == "dataID")
						{
							dataId = i.Value.ToString();
						}
						if (i.Name == "operation")
						{
							prefix = i.Value.ToString();
						}
					}

					if (prefix == "")
					{
						prefix = "list";
					}

					bool okay = false;

					if (sourceType != "")
					{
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
											if (data.Rows.Count > 1)
											{
												var list = new List<Dictionary<string, object>>();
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
								resp.data = e.Data;

							}


						}
					}

					if (pageId != "")
					{
						Dictionary<string, string> values = new Dictionary<string, string>();


						var colums = Helper.GetDatabaseTableColumns(pageId);

						if (colums != null && colums.Count != 0)
						{
							foreach (var v in values1)
							{
								foreach (var i in colums)
								{
									if (v.Key == i)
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
							int id = 0;

							if (prefix.ToLower() == "create")
							{
								var data = Helper.CreateData(pageId, values);
								try
								{
									if (data.Count > 0)
									{
										resp.message = pageId + " = " + data["id"];
										resp.data = data;
										resp.status = "SUCCESS";
									}
									else
									{
										resp.message = "Data create failed";
										resp.status = "FAILED";
									}
								}
								catch (Exception ex)
								{

									resp.message = "Data update failed";
									resp.status = "FAILED";
									resp.data = id;
								}


							}
							if (prefix.ToLower() == "update")
							{
								var data = Helper.UpdateData(pageId, dataId, values);
								try
								{
									if (data.Count > 0)
									{
										resp.message = pageId + " = " + data["id"];
										resp.data = data;
										resp.status = "SUCCESS";
									}
									else
									{
										resp.message = "Data update failed";
										resp.status = "FAILED";
									}
								}
								catch (Exception ex)
								{
									resp.message = "Data update failed";
									resp.status = "FAILED";
									resp.data = ex.Message;
								}


							}
							if (prefix.ToLower() == "show")
							{
								resp.message = pageId + " = " + dataId;
								resp.data = Helper.ShowData(pageId, dataId);
								resp.status = "SUCCESS";


							}
							if (prefix.ToLower() == "list")
							{

								resp.message = pageId;
								resp.status = "SUCCESS";
								if (pageId == "entities")
								{
									resp.data = Helper.ListDataEntities(pageId, values);
								}
								else
								{
									resp.data = Helper.ListData(pageId, values);
								}
								





							}


						}
						else
						{
							resp.status = "ERROR";
							resp.message = "Object not provided";
							resp.data = null;
						}
					}




				}
				catch (Exception ex)
				{
					resp.message = ex.Message;
					resp.data = ex;
					resp.status = "failed";

				}
			}
            else
            {
				resp.message = "Unauthorised. Invalid accessToken or not provided.";
				resp.data = null;
				resp.status = "ERROR";
			}
           
            return resp;
        }

  

    }
}