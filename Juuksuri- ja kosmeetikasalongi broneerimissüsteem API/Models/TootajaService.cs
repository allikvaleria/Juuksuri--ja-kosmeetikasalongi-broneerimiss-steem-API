namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models
{
    public class TootajaService
    {
        public int TootajaId { get; set; }
        public User Tootaja { get; set; }

        public int ServiceId { get; set; }
        public Service Service { get; set; }
    }

}
