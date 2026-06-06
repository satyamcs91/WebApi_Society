using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
using WebApi_Society.Helpers;
using WebApi_Society.Models;
using Microsoft.AspNetCore.Cors;

namespace WebApi_Society.Controllers
{

    [ApiController]
    [EnableCors("AllowOrigin")]
    public class SocityController : ControllerBase
    {
        DBHelper dbHelper = new DBHelper();


        [Route("api/add-building")]
        [HttpPost]
        public IActionResult CreateBuilding([FromBody] Buildings building)
        {
            try
            {

                var parameters = new SqlParameter[]
                {
                new SqlParameter("@socityid",building.SocityId),
                new SqlParameter("@clientid", building.ClientId),
                new SqlParameter("@buildingName", building.BuildingName),

                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("Add_Buildings", parameters);
                if (isaffected > 0)
                {
                    return Ok($"{building.BuildingName} Created Succsefully");
                }
                else
                {
                    return StatusCode(500, $"Can Not Create {building.BuildingName},Already Exists");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }


        [Route("api/add-flats")]
        [HttpPost]
        public IActionResult CreateFlats([FromBody] Flats flats)
        {
            try
            {

                var parameters = new SqlParameter[]
                {
                new SqlParameter("@Blockid",flats.BuildingId),
                new SqlParameter("@clientId", flats.ClientId),
                new SqlParameter("@flatno", flats.FlatNo),

                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("Add_Flats", parameters);
                if (isaffected > 0)
                {
                    return Ok($"{flats.FlatNo} Created Succsefully");
                }
                else
                {
                    return StatusCode(500, $"Can Not Create {flats.FlatNo},Already Exists");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }

        [Route("api/get-blocks")]
        [HttpGet]
        public IActionResult GetBlocks(int ClientId,int SocityId)
        {
            try
            {
                List<BlockInfo> blocks = new List<BlockInfo>();
                var parameters = new SqlParameter[]{ new SqlParameter("@clientId", ClientId) ,
                    new SqlParameter("@socityid", SocityId)
                };
                DataTable dt = dbHelper.ExecuteStoredProcedure("Get_Blocks", parameters);
                if (dt.Rows.Count> 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        blocks.Add(new BlockInfo
                        {
                            BuildingId = row.Field<int>("block_id"),
                            BuildingName = row.Field<string>("block_name"),
                          //  FlatCount = row.Field<int>("FlatCount"),

                        });
                    }
                    return Ok(blocks);
                }
                else
                {
                   return  StatusCode(500, "Something Went Wrong");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message =  ex.Message });
            }
        }


        [Route("api/get-socity")]
        [HttpGet]
        public IActionResult GetSociety(int ClientId)
        {
            try
            {
                List<BlockInfo> blocks = new List<BlockInfo>();

                var parameters = new SqlParameter[] { new SqlParameter("@clientId", ClientId) };
                SqlDataReader dt = dbHelper.ExecuteStoredProcedureReader("Get_Society", parameters);
                if (dt != null)
                {
                    var socities = dt.Cast<IDataRecord>()
                        .Select(x => new
                        {
                            socityid = (int)x["socity_id"],
                            cityid = (int)x["city_id"],
                            clientid = (int)x["client_id"],
                            socityname = (string)x["socity_name"],
                            creatdate = (DateTime)x["create_date"],
                            noofblocks = (int)x["no_of_blocks"]

                        }).ToList();
                   
                    return Ok(socities);
                }
                else
                {
                    return StatusCode(500, "Something Went Wrong");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }


        [Route("api/get-flats")]
        [HttpGet]
        public IActionResult GetFlats(int ClientId,int blockid)
        {
            try
            {
                var parameters = new SqlParameter[] { new SqlParameter("@blockid", blockid), new SqlParameter("@clientId", ClientId) };
                SqlDataReader dt = dbHelper.ExecuteStoredProcedureReader("GetFlats", parameters);
                if (dt != null)
                {
                    var flats = dt.Cast<IDataRecord>()
                        .Select(x => new
                        {
                            flat_id = (int)x["flat_id"],
                            block_id = (int)x["block_id"],
                            flat_no = (string)x["flat_no"],
                            area = (string)x["area"],
                            noofroom = (int)x["noofroom"],
                            bathrooms = (int)x["bathrooms"]

                        }).ToList();

                    return Ok(flats);
                }
                else
                {
                    return StatusCode(500, "Something Went Wrong");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }


        [Route("api/add-socity")]
        [HttpPost]
        public IActionResult CreateSocity([FromBody] List<Society> socities)
        {
            try
            {

                var socityparameters = new SqlParameter[]
                {
                new SqlParameter("@cityid",socities[0].cityid),
                new SqlParameter("@clientid", socities[0].clientid),
                new SqlParameter("@socityname", socities[0].SocityName),
                new SqlParameter("@noofblocks", socities.Count),
                new SqlParameter("@ScopeIdentity", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };
                int issocityaffected = dbHelper.ExecuteStoredProcedureNonQueryWithScopeidentity("AddSocity", socityparameters);
                if (issocityaffected > 0)
                {
                    int socityid = Convert.ToInt32(socityparameters[4].Value);
                    if (socityid > 0)
                    {
                        foreach (var block in socities)
                        {
                            var blocksparameters = new SqlParameter[]                      
                            {                     
                                new SqlParameter("@socityid",socityid),                      
                                new SqlParameter("@clientid", socities[0].clientid),                      
                                new SqlParameter("@blockname", block.BlockName),                      
                                new SqlParameter("@nooffloors", block.Floors),                     
                                new SqlParameter("@ScopeIdentity", SqlDbType.Int) { Direction = ParameterDirection.Output }                     
                            };                      
                            int isblockaffected = dbHelper.ExecuteStoredProcedureNonQueryWithScopeidentity("AddBlocks", blocksparameters);
                            if (isblockaffected > 0)
                            {
                                int blockid = Convert.ToInt32(blocksparameters[4].Value);
                                if(blockid > 0)
                                {
                                    foreach (var flat in block.Flats)
                                    {
                                        var flatsparameters = new SqlParameter[]                             
                                        {                             
                                            new SqlParameter("@blockid",blockid),                            
                                            new SqlParameter("@clientid", socities[0].clientid),                            
                                            new SqlParameter("@flatno", flat),                                                                       
                                        };
                                        dbHelper.ExecuteStoredProcedureNonQuery("AddFlats", flatsparameters);
                                    }
                                 }
                            }
                        }

                    }
                    return Ok();
                }
                else
                {
                    return StatusCode(500, $"something went wrong");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }



    }
}
