using System.Text.Json.Serialization;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models
{
    public class Meeldetuletused
    {
        [JsonIgnore]
        public int Id { get; set; }  
        public int BroneeringId { get; set; } 
        [JsonIgnore]
        public Broneeringud? Broneering { get; set; }
        public DateTime SendTime { get; set; }  
        public bool Sent { get; set; }          
    }
}
