using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using WebApi_Society.Helpers;
using WebApi_Society.Models;
using static System.Reflection.Metadata.BlobBuilder;

namespace WebApi_Society.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        DBHelper dbHelper = new DBHelper();

        [Route("api/user-signup")]
        [HttpPost]
        public IActionResult UserSignup([FromBody] User building)
        {
            try
            {

                var parameters = new SqlParameter[]
                {
                new SqlParameter("@first_name",building.FirstName),
                new SqlParameter("@last_name", building.LastName),
                new SqlParameter("@email", building.Email),
                new SqlParameter("@phone", building.Phone),
                new SqlParameter("@password", building.PasswordHash),
                   

                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("UserSignUp", parameters);
                if (isaffected > 0)
                {
                    return Ok($"User Created Succsefully");
                }
                else
                {
                    return StatusCode(500, $"This Email or Phone,Already Exists ");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }


        [Route("api/user-login")]
        [HttpPost]
        public IActionResult UserLogin([FromBody] UserLogin building)
        {
            try
            {
                UserInfo info = new UserInfo();
                var parameters = new SqlParameter[]
                {              
                new SqlParameter("@email", building.Email),
                new SqlParameter("@password", building.Password),


                };

                DataTable dt = dbHelper.ExecuteStoredProcedure("UserLogin", parameters);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        info.userid = DBNull.Value.Equals(row["user_id"]) ? 0 : row.Field<int>("user_id");
                        info.clientid = DBNull.Value.Equals(row["client_id"]) ? 0 : row.Field<int>("client_id");
                        info.firstname = row.Field<string>("first_name");
                        info.lastname = row.Field<string>("last_name");
                        info.email = row.Field<string>("email");
                        info.phone = row.Field<string>("phone");
                        info.image = row.Field<string>("image");
                        info.socityname = row.Field<string>("socity_name");
                        info.block = row.Field<string>("block_name");
                        info.flatno = row.Field<string>("flat_no");

                    }
                    return Ok(info);
                }
                else
                {
                    return StatusCode(400, "Email or password is inavalid");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }
    }


}
