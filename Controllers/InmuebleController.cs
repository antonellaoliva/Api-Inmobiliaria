using InmobiliariaApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace InmobiliariaApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    [Route("api/[controller]")]
    public class InmuebleController : ControllerBase
    {
        private readonly ApplicationDbContext applicationDbContext;
        private readonly IConfiguration configuration;
        private readonly IHttpContextAccessor contextAccessor;
        private readonly IWebHostEnvironment environment;

        public InmuebleController(ApplicationDbContext applicationDbContext, IConfiguration configuration, IHttpContextAccessor contextAccessor, IWebHostEnvironment environment)
        {
            this.applicationDbContext = applicationDbContext;
            this.configuration = configuration;
            this.contextAccessor = contextAccessor;
            this.environment = environment;
        }
        [HttpGet("obtener")]
        public async Task<ActionResult<List<Inmueble>>> Get()
        {

            try
            {

                var email = HttpContext.User.FindFirst(ClaimTypes.Email).Value;

                var propietario = await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == email);

                var inmuebles = await applicationDbContext.Inmuebles.Where(x => x.IdPropietario == propietario.Id).ToListAsync();


                return inmuebles;


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message.ToString());

            }


        }
        [HttpGet("contrato")]
        public async Task<ActionResult<List<Inmueble>>> GetAlquilados()
        {

            try
            {

                var email = HttpContext.User.FindFirst(ClaimTypes.Email).Value;
                var propietario = await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == email);
                var inmuebles = await applicationDbContext.Inmuebles.Join(
                    applicationDbContext.Contratos.Where(x => x.FechaHasta > DateTime.Now && x.FechaDesde < DateTime.Now),
                    inm => inm.Id,
                    com => com.IdInmueble,
                    (inm, com) => inm)
                    .Where(x => x.IdPropietario == propietario.Id).ToListAsync();

                return inmuebles;


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message.ToString());

            }
        }
        [HttpPut("{id}")]//Cambiar Estado
        public async Task<ActionResult<Inmueble>> Put([FromForm] byte estado, int id)
        {

            try
            {

                var email = HttpContext.User.FindFirst(ClaimTypes.Email).Value;
                var propietario = await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == email);
                Inmueble inmuebleV = await applicationDbContext.Inmuebles.FirstOrDefaultAsync(x => x.Id == id && x.IdPropietario == propietario.Id);
                if (inmuebleV == null)
                {
                    return NotFound();
                }

                inmuebleV.Estado = estado;
                applicationDbContext.Update(inmuebleV);
                await applicationDbContext.SaveChangesAsync();
                return inmuebleV;

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }

        [HttpPost("crear")]
        public async Task<ActionResult<Inmueble>> Crear([FromForm] Inmueble inmueble, IFormFile ImagenInmo)
        {
            try
            {
                var email = HttpContext.User.FindFirst(ClaimTypes.Email).Value;
                var propietario = await applicationDbContext.Propietarios.FirstOrDefaultAsync(x => x.Email == email);
                inmueble.IdPropietario = propietario.Id;

                if (ImagenInmo != null)
                {
                    string wwwPath = environment.WebRootPath;
                    string path = Path.Combine(wwwPath, "Uploads");
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    Random r = new Random();
                    string fileName = "inmueble_" + inmueble.IdPropietario + r.Next(0, 100000) + Path.GetExtension(ImagenInmo.FileName);
                    string pathCompleto = Path.Combine(path, fileName);

                    inmueble.Imagen = Path.Combine("Uploads", fileName);
                    inmueble.Estado = 0;

                    using (FileStream stream = new FileStream(pathCompleto, FileMode.Create))
                    {
                        await ImagenInmo.CopyToAsync(stream);
                    }

                    applicationDbContext.Add(inmueble);
                    await applicationDbContext.SaveChangesAsync();
                    return inmueble;
                }
                else
                {
                    return BadRequest("Debe incluir una imagen.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    
    }
}