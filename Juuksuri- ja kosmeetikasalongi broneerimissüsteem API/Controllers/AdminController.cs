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
                ProfileImageUrl = dto.ProfileImageUrl
            };

            _context.Users.Add(worker);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Töötaja lisatud edukalt" });
        }
        [HttpGet("tootajad")]
        public async Task<ActionResult> GetAllWorkersWithServices()
        {
            var workers = await _context.Users
                .Where(u => u.IsWorker || u.IsAdmin)
                .Include(u => u.TootajaServices)
                    .ThenInclude(ts => ts.Service)
                .Select(u => new
                {
                    u.Id,
                    u.Nimi,
                    u.Email,
                    u.Telefoninumber,
                    Role = u.IsAdmin ? "Admin" : "Worker",
                    u.ProfileImageUrl,
                    Services = u.TootajaServices
                        .Select(ts => new
                        {
                            ts.Service.Id,
                            ts.Service.Teenuse_nimetus
                        })
                })
                .ToListAsync();

            return Ok(workers);
        }

        [HttpPost("assign-service")]
        public async Task<ActionResult> AssignServiceToWorker(int tootajaId, int serviceId)
        {
            var exists = await _context.TootajaServices
                .AnyAsync(ts => ts.TootajaId == tootajaId && ts.ServiceId == serviceId);

            if (exists)
                return BadRequest("Teenuse on juba töötajale määratud");

            var relation = new TootajaService
            {
                TootajaId = tootajaId,
                ServiceId = serviceId
            };

            _context.TootajaServices.Add(relation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Teenus määratud töötajale" });
        }

        [HttpDelete("remove-service")]
        public async Task<ActionResult> RemoveServiceFromWorker(int tootajaId, int serviceId)
        {
            var relation = await _context.TootajaServices
                .FirstOrDefaultAsync(ts => ts.TootajaId == tootajaId && ts.ServiceId == serviceId);

            if (relation == null)
                return NotFound("Seost ei leitud");

            _context.TootajaServices.Remove(relation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Teenus eemaldatud töötajalt" });
        }

        [HttpGet("services")]
        public async Task<ActionResult> GetAllServices()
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

        [HttpPost("service")]
        public async Task<ActionResult<Service>> AddService(Service service)
        {
            await _context.Services.AddAsync(service);
            await _context.SaveChangesAsync();

            return Ok(service);
        }

        [HttpGet("broneeringud")]
        public async Task<ActionResult> GetAllBookings()
        {
            var bookings = await _context.Broneeringuds
                .Include(b => b.Tootaja)
                .Include(b => b.Services)
                .Select(b => new
                {
                    b.Id,
                    b.Klient_nimi,
                    b.Telefoninumber,
                    Tootaja_nimi = b.Tootaja!.Nimi,
                    Teenuse_nimetus = b.Services!.Teenuse_nimetus,
                    b.StartTime,
                    b.Staatus
                })
                .ToListAsync();

            return Ok(bookings);
        }

        [HttpDelete("broneeringud/{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Broneeringuds.FindAsync(id);

            if (booking == null)
                return NotFound("Broneeringut ei leitud");

            _context.Broneeringuds.Remove(booking);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Broneering kustutatud" });
        }
    }
}
