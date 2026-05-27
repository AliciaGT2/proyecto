using AutoMapper;
using Ein.DTOS;
using EIN.Entidades;
using EINCentroComputo.DATA.DataContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace EinCentroComputo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GruposController : ControllerBase
    {
        private readonly BaseContext _context;
        private readonly IMapper _mapper;
        public GruposController(BaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult lista()
        {
            var lista = _context.Grupos
                .Include(x => x.Generacion)
                .Select(x => _mapper.Map<GrupoGetDTO>(x))
                .ToList();

            return Ok(lista);


        }
        [HttpPost]
        public IActionResult agregar([FromBody] GrupoSetDto newobj)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();
                var obj = _mapper.Map<GrupoEntity>(newobj);
                _context.Grupos.Add(obj);
                _context.SaveChanges();
                return CreatedAtAction(nameof(lista), newobj);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        




    }

            
    
}




