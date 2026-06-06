using System.Data;

namespace WebApi_Society.Models
{
    public class CreateClient
    {
        public int ClientId { get; set; }
        public int CityId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string ContactEmail { get; set; }
        public string SocietyName { get; set; }
        public string Password { get; set; }
    }

    public class User
    {
       
        public string PasswordHash { get; set; } = "default_password_hash";
      
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
       
    }

    public class UserLogin
    {
       
        public string Password { get; set; } 
       
        public string Email { get; set; } 
       
    }


    public class ClientData
    {
        public int ClientId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPerson { get; set; }
        public string SocietyName { get; set; }
        public int SocietyId { get; set; }
        public string City { get; set; }

        public string Token { get; set; }
        public int CityId { get; set; }
    }

    public class AdminLogin
    {

        public string Password { get; set; }

        public string Email{ get; set; }

    }


    public class Cities
    {

        public int Id { get; set; }

        public string Name { get; set; }

    }


    public class Socities
    {

        public int SocityId { get; set; }

        public int ClientId { get; set; }

        public string Socity { get; set; }

    }

    public class LoginInfo
    {
        public int UserID { get; set; }       
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;       
        public string AuthToken { get; set; }
        public string SocietyName { get; set; }
        public string Message { get; set; }
        public byte[] UserImage { get; set; }
    }


    public class UserInfo
    {
        public int userid { get; set; }
        public int clientid { get; set; }
        public string firstname { get; set; } = string.Empty;
        public string lastname { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string image { get; set; }
        public string socityname { get; set; }
        public string block { get; set; }
        public string flatno { get; set; }
    }
}
