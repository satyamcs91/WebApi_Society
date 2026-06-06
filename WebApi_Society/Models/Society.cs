namespace WebApi_Society.Models
{
    public class Society
    {
        public int cityid { get; set; }
        public int clientid { get; set; }
        public int noofblocks { get; set; }
        public string SocityName { get; set; }
        public string BlockName { get; set; }
        public int Floors { get; set; }
        public int FlatsOnFirstFloor { get; set; }
        public List<string> Flats { get; set; }



    }

    public class Buildings
    {
        public int SocityId { get; set; }
        public int ClientId { get; set; }
        public string BuildingName { get; set; }

    }

    public class Flats
    {
        public int BuildingId { get; set; }
        public int ClientId { get; set; }
        public string FlatNo { get; set; }

    }

    public class BlockInfo
    {
        public int BuildingId { get; set; }
        public string BuildingName { get; set; }
        public int FlatCount { get; set; }

    }


}
