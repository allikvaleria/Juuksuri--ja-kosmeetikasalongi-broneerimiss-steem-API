using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Data;
using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class KlientController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KlientController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Просмотр сотрудников
        [HttpGet("tootajad")]
        public async Task<ActionResult<IEnumerable<object>>> GetAllWorkers()
        {
            var workers = await _context.Users
                .Where(u => u.IsWorker || u.IsAdmin)
                .Select(u => new
                {
                    u.Id,
                    u.Nimi,
                    u.Email,
                    u.Telefoninumber,
                    Role = u.IsAdmin ? "Admin" : "Worker",
                    ProfileImageUrl = u.ProfileImageUrl
                })
                .ToListAsync();

            return Ok(workers);
        }

        // 1) ПОЛУЧИТЬ СПИСОК УСЛУГ (название, цена, длительность, описание)
        [HttpGet("services")]
        public async Task<ActionResult<IEnumerable<Service>>> GetServices()
        {
            var services = await _context.Services
                .Select(s => new
                {
                    s.Id,
                    s.Teenuse_nimetus,
                    s.Kirjeldus,
                    s.Kestus,
                    s.Hind,
                    s.ImageUrl
                })
                .ToListAsync();

            return Ok(services);
        }

        // 3) СОЗДАТЬ БРОНИРОВАНИЕ
        [HttpPost("booking")]
        public async Task<ActionResult> CreateBooking([FromBody] Broneeringud booking)
        {
            // Проверка обязательных полей
            if (string.IsNullOrEmpty(booking.Klient_nimi) || string.IsNullOrEmpty(booking.Telefoninumber))
                return BadRequest("Klient_nimi ja Telefoninumber peavad olema täidetud");

            // Проверка работника по Id
            var tootaja = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == booking.TootajaId && u.IsWorker);

            if (tootaja == null)
                return BadRequest("Töötajat ei leitud");

            // Проверка услуги по Id
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == booking.ServiceId);

            if (service == null)
                return BadRequest("Teenust ei leitud");

            // Статус по умолчанию
            booking.Staatus = false;

            _context.Broneeringuds.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Broneering on loodud" });
        }

        // 4) УДАЛИТЬ БРОНИРОВАНИЕ (только если до начала > 24 часов)
        [HttpDelete("booking/{id}")]
        public async Task<ActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Broneeringuds.FindAsync(id);

            if (booking == null)
                return NotFound("Broneeringut ei leitud");

            // Проверка 24 часов
            if ((booking.StartTime - DateTime.UtcNow).TotalHours < 24)
                return BadRequest("Kustutada saab ainult hiljemalt 24 tundi enne teenuse algust.");

            _context.Broneeringuds.Remove(booking);

            // удаляем напоминание
            var reminder = await _context.Meeldetuletuseds
                .FirstOrDefaultAsync(r => r.BroneeringId == id);

            if (reminder != null)
                _context.Meeldetuletuseds.Remove(reminder);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Broneering on kustutatud" });
        }
    }
}
