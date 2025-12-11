using System.Text.Json.Serialization;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models
{
    public class Tootaja
    {
        public string Nimi { get; set; }
        public string Email { get; set; }
        public string Telefoninumber { get; set; }
        public string Parool { get; set; }
        public string? ProfileImageUrl { get; set; }  // ссылка на картинку
        [JsonIgnore]
        public bool IsAdmin { get; set; } = false;
    }
}
