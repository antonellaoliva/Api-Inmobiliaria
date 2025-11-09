using InmobiliariaApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace InmobiliariaApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    [Route("api/[controller]")]
    public class PropietarioController : ControllerBase
    {
        private readonly ApplicationDbContext applicationDbContext;
        private readonly IConfiguration configuration;
        private readonly IHttpContextAccessor contextAccessor;

        public PropietarioController(ApplicationDbContext applicationDbContext, IConfiguration configuration, IHttpContextAccessor contextAccessor)
        {
            this.applicationDbContext = applicationDbContext;
            this.configuration = configuration;
            this.contextAccessor = contextAccessor;
        }

        [AllowAnonymous]
        [HttpGet("hash")]
        public ActionResult<string> GenerarHash(string clave)
        {
            string salt = configuration["Salt" ];
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: clave,
                salt: Encoding.ASCII.GetBytes(salt),
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 1000,
                numBytesRequested: 256 / 8));

            return Ok(hashed);
        }


        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<TokenDto>> Login([FromForm]UsuarioView login)
        {
             
            try
            {
                if (ModelState.IsValid)
                {
                    Propietario propietario = await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == login.Email);

                    string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                             password: login.Clave,
                             salt: System.Text.Encoding.ASCII.GetBytes(configuration["Salt"] ?? ""),
                             prf: KeyDerivationPrf.HMACSHA1,
                             iterationCount: 1000,
                             numBytesRequested: 256 / 8));
                             
                    Console.WriteLine("Clave ingresada: " + login.Clave);
                    Console.WriteLine("Hash generado: " + hashed);
                    Console.WriteLine("Hash esperado: " + propietario?.Clave);


                    if (propietario == null || propietario.Clave != hashed)
                    {

                        return NotFound();

                    }


                    return Ok( new TokenDto { Token = GenerarTokenJWT(login) });
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message.ToString());

            }
            
        }
        [HttpGet("obtenerusuario")]
        public async Task<ActionResult<Propietario>> ObtenerUsuario()
        {
            try
            {

                var email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;

                if (string.IsNullOrEmpty(email))
                    return Unauthorized("No se pudo obtener el email del token.");

                return await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == email);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("cambiarClave")]
        public async Task<IActionResult> CambiarClave([FromForm] string claveActual, [FromForm] string claveNueva)
        {
            var email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
                return Unauthorized("No se pudo obtener el email del token.");

            var propietario = await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == email);
            if (propietario == null)
                return NotFound();

            string hashedActual = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: claveActual,
                salt: Encoding.ASCII.GetBytes(configuration["Salt"] ?? ""),
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 1000,
                numBytesRequested: 256 / 8));

            if (hashedActual != propietario.Clave)
                return BadRequest("La clave actual no es correcta.");

            propietario.Clave = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: claveNueva,
                salt: Encoding.ASCII.GetBytes(configuration["Salt"] ?? ""),
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 1000,
                numBytesRequested: 256 / 8));

            await applicationDbContext.SaveChangesAsync();

            return Ok("Contraseña actualizada correctamente.");
        }

       [HttpPut("actualizar")]
        public async Task<ActionResult<Propietario>> ActualizarPerfil([FromBody] PropietarioPerfilDTO dto)
        {
            var email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;
            var propietario = await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == email);

            if (propietario == null) return Unauthorized();

            propietario.Nombre = dto.Nombre;
            propietario.Apellido = dto.Apellido;
            propietario.Telefono = dto.Telefono;
            propietario.Avatar = dto.Avatar;

            applicationDbContext.Update(propietario);
            await applicationDbContext.SaveChangesAsync();

            return propietario;
        }


                private string GenerarTokenJWT(UsuarioView usuarioInfo)
        {
            // CREAMOS EL HEADER //
            var _symmetricSecurityKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["JWT:ClaveSecreta"])
                );
            var _signingCredentials = new SigningCredentials(
                    _symmetricSecurityKey, SecurityAlgorithms.HmacSha256
                );
            var _Header = new JwtHeader(_signingCredentials);

            // CREAMOS LOS CLAIMS //
            var _Claims = new[] {
                new Claim(ClaimTypes.Email, usuarioInfo.Email),
    
            };

            // CREAMOS EL PAYLOAD //
            var _Payload = new JwtPayload(
                    issuer: configuration["JWT:Issuer"],
                    audience: configuration["JWT:Audience"],
                    claims: _Claims,
                    notBefore: DateTime.UtcNow,
                    // Exipra a la 24 horas.
                    expires: DateTime.UtcNow.AddHours(24)
                );

            // GENERAMOS EL TOKEN //
            var _Token = new JwtSecurityToken(
                    _Header,
                    _Payload
                );

            return new JwtSecurityTokenHandler().WriteToken(_Token);
        }
    }
}