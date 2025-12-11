using System.Text.Json.Serialization;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models
{
    public class User
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string Nimi { get; set; }
        public string Email { get; set; }
        public string Telefoninumber { get; set; }
        public string Parool { get; set; }
        public bool IsAdmin { get; set; } = false;  // false - user, true - administraator
        public bool IsWorker { get; set; } = false; // Работник салона
        
        // Ссылка на картинку профиля сотрудника
        public string? ProfileImageUrl { get; set; }
    }
}
