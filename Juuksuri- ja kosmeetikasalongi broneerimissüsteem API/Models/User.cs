using System.Text.Json.Serialization;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Nimi { get; set; }
        public string Email { get; set; }
        public string Telefoninumber { get; set; }
        public string Parool { get; set; }

        public string? ProfileImageUrl { get; set; }

        public bool IsAdmin { get; set; }
        public bool IsWorker { get; set; }

        public ICollection<TootajaService> TootajaServices { get; set; }
    }
}
