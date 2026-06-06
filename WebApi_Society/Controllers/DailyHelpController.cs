using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using WebApi_Society.Helpers;
using WebApi_Society.Models;

namespace WebApi_Society.Controllers
{
    [ApiController]
    [EnableCors("AllowOrigin")]

    public class DailyHelpController : ControllerBase
    {
        DBHelper dbHelper = new DBHelper();

        [Route("api/create-help-category")]
        [HttpPost]
        public IActionResult CreateHelp([FromBody] HelpCategory help)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                new SqlParameter("@category",help.Category),
              
                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("CreateHelpCategory", parameters);
                if (isaffected > 0)
                {
                    return Ok($"Created Succsefully");
                }
                else
                {
                    return StatusCode(500, $"A category With Same Name Already Exists");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }

       
        
        
        [Route("api/create-daily-help")]
        [HttpPost]
        public IActionResult CreateDailyHelp([FromBody] DailyHelp help)
        {
            try
            {
                var parameters = new SqlParameter[]
                {                  
                  new SqlParameter("@ClientId",help.ClientId),
                  new SqlParameter("@Name",help.Name),
                  new SqlParameter("@Phone",help.Phone),
                  new SqlParameter("@AadharNo",help.AadharNo),
                  new SqlParameter("@Document",help.Document),
                  new SqlParameter("@Image",help.Image),
                  new SqlParameter("@Category",help.Category),
                  new SqlParameter("@Passcode",dbHelper.GenerateRandomCode()),
                  new SqlParameter("@WorkedIn",0),                  
                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("InsertDailyHelp", parameters);
                if (isaffected > 0)
                {
                    return Ok($"Created Succsefully");
                }
                else
                {
                    return StatusCode(500, $"A category With Same Name Already Exists");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }


        [Route("api/verify-dailyhelp")]
        [HttpGet]
        public IActionResult signinguard(string Passcode, int clientid)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                   new SqlParameter("@Passcode", Passcode),
                   new SqlParameter("@clientid", clientid),
                };
                DataTable dt = dbHelper.ExecuteStoredProcedure("GetDailyHelp", parameters);
                if (dt.Rows.Count > 0)
                {
                    GetHelp help = new GetHelp();
                    foreach (DataRow dr in dt.Rows)
                    {
                        help.Name = dr.Field<string>("name");
                        help.Phone = dr.Field<string>("phone");
                        help.Category = dr.Field<string>("category");               
                    }
                    return Ok(help);
                }
                else
                {
                    return StatusCode(500, "Passcode is wrong");
                }

            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [Route("api/checkin-dailyhelp")]
        [HttpPost]
        public IActionResult CheckinHelp([FromBody] checkinHelp help)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                 new SqlParameter("@Dailyhelpid",help.DailyHelpId),
                 new SqlParameter("@clientid",help.ClientId),
                 new SqlParameter("@name",help.Name),
                 new SqlParameter("@checkintime",help.CheckinTime),

                };
                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("CheckinHelp", parameters);
                // push notification to the users tha maid name has been checked into your socity
                if (isaffected > 0)
                {
                    return Ok($"Checked in");
                }
                else
                {
                    return StatusCode(500, $"Something Went Wrong");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }

        [Route("api/checkedin-helpers")]
        [HttpGet]
        public IActionResult CheckedInHelpers(int clientid)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                  
                   new SqlParameter("@clientid", clientid),
                };
                DataTable dt = dbHelper.ExecuteStoredProcedure("CheckedinHelpers", parameters);
                if (dt.Rows.Count > 0)
                {
                    GetHelp help = new GetHelp();
                    foreach (DataRow dr in dt.Rows)
                    {
                        help.Name = dr.Field<string>("name");                       
                    }
                    return Ok(help);
                }
                else
                {
                    return StatusCode(500, "No Helpers Availble In Socity");
                }

            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

    }
}
