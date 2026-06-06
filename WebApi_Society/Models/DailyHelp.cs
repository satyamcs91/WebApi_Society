namespace WebApi_Society.Models
{
    public class DailyHelp
    {
        public int DailyHelpID { get; set; }
        public int ClientId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string AadharNo { get; set; }
        public string Document { get; set; }
        public string Image { get; set; }
        public string Category { get; set; }
        public string Passcode { get; set; }
        public int WorkedIn { get; set; }
    }

    public class HelpCategory
    {
        public string Category { get; set; }
    }

    public class GetHelp
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string Phone { get; set; }

    }

    public class checkinHelp
    {
        public int DailyHelpId { get; set; }
        public int ClientId { get; set; }
        public string Name { get; set; }
        public DateTime CheckinTime { get; set; }


    }
}
