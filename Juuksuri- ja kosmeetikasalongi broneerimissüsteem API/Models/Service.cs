using System.Text.Json.Serialization;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models
{
    public class Service
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string Teenuse_nimetus { get; set; }
        public string Kirjeldus { get; set; }
        public decimal Kestus { get; set; }
        public decimal Hind { get; set; }
        public string? ImageUrl { get; set; }

        [JsonIgnore]
        public ICollection<TootajaService>? TootajaServices { get; set; }

    }
}
