using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_Society.Models;
using WebApi_Society.Helpers;
using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Cors;
using static System.Net.WebRequestMethods;
using Newtonsoft.Json;

namespace WebApi_Society.Controllers
{
   
    [ApiController]
    [EnableCors("AllowOrigin")]
    public class LoginController : ControllerBase
    {
        DBHelper dbHelper = new DBHelper();

       


        [Route("api/create-client")]
        [HttpPost]
        public IActionResult CreateClient([FromBody] CreateClient client)
        {
            try
            {
                int clientid = JwtHelper.GenerateClientId();              
                var parameters = new SqlParameter[]
                {
                new SqlParameter("@client_id",clientid),
                new SqlParameter("@name", client.Name),
                new SqlParameter("@address", client.Address),
                new SqlParameter("@contact_person", client.ContactPerson),
                new SqlParameter("@contact_email", client.ContactEmail),
                new SqlParameter("@socity_name", client.SocietyName),             
                new SqlParameter("@password", client.Password),
                new SqlParameter("@city_id", client.CityId),
                };
             
                int isaffected =  dbHelper.ExecuteStoredProcedureNonQuery("New_Client", parameters);
                if (isaffected > 0)
                {
                    return Ok("Client Created Succsefully,Verification is Pending");
                }
                else
                {
                    return StatusCode(500,"Can Not Create Client,Contact Support");
                }
              
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }


      


        [Route("api/client-login")]
        [HttpPost]
        public IActionResult signinuser([FromBody] UserLogin user)
        {
            try
            {
                ClientData clientinfo = new ClientData();
                var parameters = new SqlParameter[]
                {
                new SqlParameter("@email", user.Email),
                new SqlParameter("@password", user.Password),

                };

                // Call the stored procedure to insert the user
                DataTable dt = dbHelper.ExecuteStoredProcedure("ClientLogin", parameters);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        clientinfo.ClientId = row.Field<int?>("client_id") ?? 0;
                        clientinfo.Name = row.Field<string>("name") ?? "";
                        clientinfo.Address = row.Field<string>("address") ?? "";
                        clientinfo.ContactEmail = row.Field<string>("contact_email") ?? "";
                        clientinfo.ContactPerson = row.Field<string>("contact_person") ?? "";
                      //  clientinfo.SocietyName = row.Field<string>("socity_name") ?? "";
                      //  clientinfo.SocietyId = row.Field<int?>("socity_id") ?? 0;
                      //  clientinfo.CityId =  row.Field<int?>("city_id") ?? 0;
                      //  clientinfo.City = row.Field<string>("city") ?? "";
                        clientinfo.Token =  JwtHelper.GenerateJwtToken(clientinfo.ClientId);

                    }
                    return Ok(clientinfo);
                }
                else
                {
                    return StatusCode(405, "Invalid Email or Password"); // Failure response
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


       

        [Route("api/forgot-password")]
        [HttpGet]
        public IActionResult ForgotPassword(string email)
        {
            try
            {
                LoginInfo userinfo = new LoginInfo();
                var parameters = new SqlParameter[]
                {
                new SqlParameter("@Email", email)

                };

                // Call the stored procedure to insert the user
                DataTable dt = dbHelper.ExecuteStoredProcedure("CheckIfUser_Exists", parameters);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        userinfo.UserID = row.Field<int?>("UserId") ?? 0;
                        userinfo.FirstName = row.Field<string>("FirstName") ?? "";
                        userinfo.LastName = row.Field<string>("LastName") ?? "";
                        userinfo.Phone = row.Field<string>("Phone") ?? "";
                        userinfo.Email = row.Field<string>("Email") ?? "";                       

                    }

                    if (userinfo != null )
                    {
                        int OTP = dbHelper.GenerateOTP();

                        var Otpparameters = new SqlParameter[]
                        { 
                            new SqlParameter("@OTP", OTP),
                            new SqlParameter("@UserId", userinfo.UserID),
                            new SqlParameter("@Email", userinfo.Email),
                        };

                        int isOTPInserted = dbHelper.ExecuteStoredProcedureNonQuery("UpdateUserOtp", Otpparameters);
                        if (isOTPInserted > 0)
                        {
                            userinfo.Message = "An OTP Has been sent to Your Registered Email Id "+ OTP;
                            return Ok(userinfo);
                        }
                        else
                        {
                            return StatusCode(500, "Something Went Wrong");
                        }

                        
                    }
                    else
                    {
                        return StatusCode(401, "Invalid Email");
                    }

                }
                else
                {
                    return StatusCode(401, "InValid Email"); // Failure response
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [Route("api/validate-otp")]
        [HttpGet]
        public IActionResult ValidateOtp(string Email,string Otp)
        {
            try
            {
                LoginInfo userinfo = new LoginInfo();
                var parameters = new SqlParameter[]
                {
                new SqlParameter("@Email", Email),
                new SqlParameter("@OTP", Otp),
                 new SqlParameter("@Message", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                }

                };

                dbHelper.ExecuteStoredProcedureNonQuery("CheckOTP", parameters);
                string message = parameters[parameters.Length - 1].Value.ToString()??"";
                return message == "Verified" ? Ok(message) : StatusCode(401, message);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [Route("api/cities")]
        [HttpGet]
        public IActionResult GetCities()
        {
            try
            {
                List< Cities> cities = new List<Cities>();
                           
                DataTable dt = dbHelper.ExecuteStoredProcedure("GetCities", null);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        cities.Add(new Cities
                        {
                            Id = row.Field<int>("city_id"),
                            Name = row.Field<string>("city")

                        });                       
                    }
                    return Ok(cities);
                }
                else
                {
                    return StatusCode(401, "Something Went Wrong"); // Failure response
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [Route("api/socities")]
        [HttpGet]
        public IActionResult GetCities(int cityid)
        {
            try
            {
                List<Socities> societies = new List<Socities>();
                var parameters = new SqlParameter[]
               {
                   new SqlParameter("@cityid", cityid),
               
               };

                DataTable dt = dbHelper.ExecuteStoredProcedure("GetSocities", parameters);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        societies.Add(new Socities
                        {
                            SocityId = row.Field<int>("socity_id"),
                            ClientId = row.Field<int>("client_id"),
                            Socity = row.Field<string>("socity_name")

                        });
                    }
                    return Ok(societies);
                }
                else
                {
                    return StatusCode(401, "Something Went Wrong"); // Failure response
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
