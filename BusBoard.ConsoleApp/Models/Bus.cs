using System.Text.Json.Serialization;

namespace BusBoard.ConsoleApp.Api
{
    public class Bus
    {
        [JsonPropertyName("lineName")]
        public string LineName { get; set; }
        [JsonPropertyName("stationName")]
        public string StationName { get; set; }
        [JsonPropertyName("destinationName")]
        public string DestinationName { get; set; }
        [JsonPropertyName("towards")]
        public string Towards { get; set; }
        [JsonPropertyName("expectedArrival")]
        public DateTime ExpectedArrival { get; set; }
        [JsonPropertyName("timeToStation")]
        public int TimeToStatation { get; set; }
        [JsonPropertyName("vehicleId")]
        public string Registration { get; set; }

    }
}