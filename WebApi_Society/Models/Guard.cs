namespace WebApi_Society.Models
{
    public class Guard
    {
        public int GuardId { get; set; }
        public int ClientId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string GuardImage { get; set; }
        public string IdProof { get; set; }
        public string AdhaarNo { get; set; }
        public string GateAssigned { get; set; }
    }

    public class ChangePassword
    {
        public int GuardId { get; set; }
        public int ClientId { get; set; }      
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }

    }


    public class AccountDetails
    {
        public int GuardId { get; set; }
        public int ClientId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
       
    }
}
