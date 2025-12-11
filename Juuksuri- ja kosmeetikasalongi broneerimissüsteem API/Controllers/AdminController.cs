using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Data;
using Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        // Добавление сотрудника
        [HttpPost("tootaja-lisamine")]
        public async Task<ActionResult> AddWorker(Tootaja dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("See e-post on juba kasutusel");

            var worker = new User
            {
                Nimi = dto.Nimi,
                Email = dto.Email,
                Telefoninumber = dto.Telefoninumber,
                Parool = BCrypt.Net.BCrypt.HashPassword(dto.Parool),
                IsWorker = true,
                IsAdmin = dto.IsAdmin,
                ProfileImageUrl = dto.ProfileImageUrl // сохраняем ссылку на картинку
            };

            _context.Users.Add(worker);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Töötaja lisatud edukalt" });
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

        // Просмотр всех клиентов
        [HttpGet("kliendid")]
        public async Task<ActionResult<IEnumerable<object>>> GetAllClients()
        {
            var clients = await _context.Users
                .Where(u => !u.IsWorker && !u.IsAdmin)  // только клиенты
                .Select(u => new
                {
                    u.Nimi,
                    u.Email,
                    u.Telefoninumber
                })
                .ToListAsync();

            return Ok(clients);
        }
        // Просмотр всех сервисов
        [HttpGet("services")]
        public async Task<ActionResult<IEnumerable<Service>>> GetAllServices()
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

        // 1) ПРОСМОТР ВСЕХ БРОНИРОВАНИЙ
        [HttpGet("broneeringud")]
        public async Task<ActionResult<IEnumerable<object>>> GetAllBookings()
        {
            var bookings = await _context.Broneeringuds
                .Include(b => b.Tootaja)
                .Include(b => b.Services)
                .Select(b => new
                {
                    b.Id,
                    Klient_nimi = b.Klient_nimi,
                    Telefoninumber = b.Telefoninumber,
                    Tootaja_nimi = b.Tootaja!.Nimi,
                    Teenuse_nimetus = b.Services!.Teenuse_nimetus,
                    b.StartTime,
                    b.Staatus
                })
                .ToListAsync();

            return Ok(bookings);
        }

        // 2) УДАЛЕНИЕ БРОНИРОВАНИЯ
        [HttpDelete("broneeringud/{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Broneeringuds.FindAsync(id);

            if (booking == null)
                return NotFound(new { message = "Broneeringut ei leitud" });

            _context.Broneeringuds.Remove(booking);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Broneering on edukalt kustutatud" });
        }

        // 3) ДОБАВЛЕНИЕ НОВОЙ УСЛУГИ
        [HttpPost("service")]
        public async Task<ActionResult<Service>> AddService(Service service)
        {
            if (service == null)
                return BadRequest("Ebaõiged andmed teenuse kohta");

            await _context.Services.AddAsync(service);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(AddService), new { id = service.Id }, service);
        }
    }
}
