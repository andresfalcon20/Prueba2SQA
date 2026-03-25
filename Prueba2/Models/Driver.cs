
using System.Text.Json.Serialization;

namespace Prueba2.Models
{
    public class F1ApiResponse
    {
        [JsonPropertyName("drivers")]
        public List<Driver> Drivers { get; set; }
    }

    public class Driver
    {
        [JsonPropertyName("driverId")]
        public string DriverId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("surname")]
        public string Surname { get; set; }

        [JsonPropertyName("nationality")]
        public string Nationality { get; set; }

        [JsonPropertyName("birthday")]
        public string Birthday { get; set; }

        [JsonPropertyName("number")]
        public int? Number { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }
}