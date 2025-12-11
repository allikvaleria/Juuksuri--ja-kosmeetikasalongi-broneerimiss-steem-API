using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models;
using System.Text.Json.Serialization;

public class Broneeringud
{
    [JsonIgnore]
    public int Id { get; set; }
    public int ServiceId { get; set; }
    [JsonIgnore]
    public Service? Services { get; set; }
    public int TootajaId { get; set; }
    [JsonIgnore]
    public User? Tootaja { get; set; }

    // Добавляем имя и телефон клиента
    public string Klient_nimi { get; set; }
    public string Telefoninumber { get; set; }

    public DateTime StartTime { get; set; }
    public bool Staatus { get; set; }
}
