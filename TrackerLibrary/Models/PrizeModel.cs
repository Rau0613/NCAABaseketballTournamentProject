using System.Globalization;

namespace TrackerLibrary.Models
{
    public class PrizeModel
    {
        public int PlaceNumber { get; set; }
        public string PlaceName { get; set; }
        public decimal? PrizeAmount { get; set; }
        public decimal? PrizePercentage { get; set; }
        public int Id { get; set; }
    }
}