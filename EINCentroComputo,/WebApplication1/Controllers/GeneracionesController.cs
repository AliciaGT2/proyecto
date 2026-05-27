using AutoMapper;
using Ein.DTOS;
using EIN.Entidades;
using EINCentroComputo.DATA.AutoMapper;
using EINCentroComputo.DATA.DataContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EinCentroComputo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneracionesController : ControllerBase
    {
        private readonly BaseContext _context;
        private readonly IMapper _mapper;
        public GeneracionesController(BaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]// obtener informacion
        public IActionResult Get()
        {
            try
            {
                var generaciones = _context.Generaciones
                .Where(x => x.EstaActivo==true)
               .Select(x => _mapper.Map<GeneracionGetDTO>(x))
               .ToList();
                if (generaciones == null || generaciones.Count == 0)
                    return NoContent();

                return Ok(generaciones);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
        [HttpPost]// agregar informacion inset
        public IActionResult Post([FromBody] GeneracionSetDTO newobj)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                var obj = _mapper.Map<GeneracionEntity>(newobj);

                _context.Generaciones.Add(obj);
                _context.SaveChanges();


                return CreatedAtAction(nameof(Get), newobj);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            
        }
            [HttpDelete("{id}")]// eliminar informacion delete
            public IActionResult Delete(int id)
        {

            try
            {
                var generacion = _context.Generaciones.Find(id);

                if (generacion == null)
                    return NotFound();

                //_context.Generaciones.Remove(generacion);
                generacion.EstaActivo = false;
                _context.Generaciones.Update(generacion);
                _context.SaveChanges();

                return Ok("Generacion eliminada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }
            [HttpPut("{id}")]// actualizar informacion update
            public IActionResult Put(int id, [FromBody] GeneracionSetDTO updatedobj)
        {
            try 
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                var generacion = _context.Generaciones.Where(X=> X.Id == id && X.EstaActivo).FirstOrDefault();
                if (generacion == null)
                    return NotFound();

                generacion.Nombre = updatedobj.Nombre;

                _context.Generaciones.Update(generacion);
                _context.SaveChanges();


                return Ok("Generacion actualizada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
                 
        }

    }
}
