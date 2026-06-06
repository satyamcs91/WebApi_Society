using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.Json;
using WebApi_Society.Helpers;
using WebApi_Society.Models;

namespace WebApi_Society.Controllers
{
    
    [ApiController]
    [EnableCors("AllowOrigin")]

    public class GuardController : ControllerBase
    {
        DBHelper dbHelper = new DBHelper();

        [Route("api/add-guards")]
        [HttpPost]
        public IActionResult AddGuards([FromBody] Guard guard)
        {
            try
            {

                var parameters = new SqlParameter[]
                {                                  
                    new SqlParameter("@client_id", guard.ClientId),
                    new SqlParameter("@name", guard.Name),
                    new SqlParameter("@address", guard.Address),
                    new SqlParameter("@email", guard.Email),
                    new SqlParameter("@phone", guard.Phone),
                    new SqlParameter("@password", guard.Password),
                    new SqlParameter("@guard_image", guard.GuardImage),
                    new SqlParameter("@id_proof", guard.IdProof),
                    new SqlParameter("@adhaar_no", guard.AdhaarNo),
                    new SqlParameter("@gate_assigned", guard.GateAssigned),
                    
                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("AddGuard", parameters);
                if (isaffected > 0)
                {
                    return Ok($"Created Succsefully");
                }
                else
                {
                    return StatusCode(500, $"Can Not Create,Already Exists");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }


        [Route("api/change-password")]
        [HttpPost]
        public IActionResult ChangePassword([FromBody] ChangePassword guard)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@guard_id", guard.GuardId),
                    new SqlParameter("@client_id", guard.ClientId),
                    new SqlParameter("@oldpassword", guard.OldPassword),
                    new SqlParameter("@password", guard.NewPassword),                  
                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("Change_Password_Guard", parameters);
                if (isaffected > 0)
                {
                    return Ok($"Password Changed");
                }
                else
                {
                    return StatusCode(500, $"Old Password Did Not Match!");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }


        [Route("api/update-account-details")]
        [HttpPost]
        public IActionResult UpdateAccountDetails([FromBody] AccountDetails account)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@guard_id", account.GuardId),
                    new SqlParameter("@client_id", account.ClientId),
                    new SqlParameter("@name", account.Name),
                    new SqlParameter("@phone", account.Phone),                                    
                    new SqlParameter("@email", account.Email),                                                                            
                    new SqlParameter("@address", account.Address)
                };

                int isaffected = dbHelper.ExecuteStoredProcedureNonQuery("Change_Account_Details", parameters);
                if (isaffected > 0)
                {
                    return Ok($"Account Details Updated Succsesfully");
                }
                else
                {
                    return StatusCode(500, $"Something went wrong");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request." + ex.Message });
            }
        }


        [Route("api/account-details")]
        [HttpGet]
        public IActionResult signinguard(int guardid, int clientid)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                   new SqlParameter("@guardid", guardid),
                   new SqlParameter("@clientid", clientid),
                };
                DataTable dt = dbHelper.ExecuteStoredProcedure("GETAccountDetails", parameters);
                if (dt.Rows.Count > 0)
                {
                    AccountDetails guard = new AccountDetails();
                    foreach (DataRow dr in dt.Rows)
                    {
                        guard.GuardId = dr.Field<int>("guard_id");
                        guard.ClientId = dr.Field<int>("client_id");
                        guard.Name = dr.Field<string>("name");
                        guard.Address = dr.Field<string>("address");
                        guard.Email = dr.Field<string>("email");
                        guard.Phone = dr.Field<string>("phone");
                     }
                    return Ok(guard);
                }
                else
                {
                    return StatusCode(500, "Invalid Email or Password");
                }

            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }


        [Route("api/guard-login")]
        [HttpGet]
        public IActionResult signinguard(string email, string password)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                   new SqlParameter("@email", email),
                   new SqlParameter("@password", password),
                };
                DataTable dt = dbHelper.ExecuteStoredProcedure("LoginGuard", parameters);
                if (dt.Rows.Count > 0)
                {
                    Guard guard = new Guard();
                    foreach (DataRow dr in dt.Rows)
                    {
                        guard.GuardId = dr.Field<int>("guard_id");
                        guard.ClientId = dr.Field<int>("client_id");
                        guard.Name = dr.Field<string>("name");
                        guard.Address = dr.Field<string>("address"); 
                        guard.Email = dr.Field<string>("email");
                        guard.Phone = dr.Field<string>("phone");
                        guard.GuardImage = dr.Field<string>("guard_image");
                    }
                    return Ok(guard);
                }
                else
                {
                    return StatusCode(500, "Invalid Email or Password");
                }

            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }
    }
}
