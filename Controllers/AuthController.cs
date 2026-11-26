
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoPortifolio.Api.Models;
using ProjetoPortifolio.Api.Data;
using ProjetoPortifolio.Api.Dto;
using ProjetoPortifolio.Api.Models;

namespace ProjetoAutenticacaoBasica.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerdto)
        {
            var novoUsuario = new Usuario
            {
                Nome = registerdto.Nome,
                Username = registerdto.Username,
                Password = registerdto.Password,
                CreatedAt = DateTime.Now
            };

            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();

            return Ok("Usuario criado com sucesso");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto logindto)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.Username == logindto.Username &&
                    u.Password == logindto.Password);

            if (usuario == null)
            {
                return NotFound("Credenciais invalidas");
            }

            return Ok(new
            {
                Nome = usuario.Nome
            });
        }
    }
}
