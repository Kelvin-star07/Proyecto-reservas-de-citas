using Capa_Negocio_Reservass;
using capa_presentacion_Reservas.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace capa_presentacion_Reservas.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GeneracionSlotController : ControllerBase
    {

        private readonly LogicageneracionSlots _slots;


        public GeneracionSlotController(LogicageneracionSlots _slots)
        {
        
            this._slots = _slots; 
       
        }

    
        [HttpGet("obtener-slots")]
        public IActionResult ObtenerSlots(DateOnly fecha, string turno)
        {

            try
            {
                var slots = _slots.GenerarSlots(fecha, turno);

                if (slots == null || !slots.Any())
                    return NotFound("No se encontró configuración o no hay slots.");

                var slotsDto = slots.Select(s => new SlotDTO
                {
                    HoraInicio = s.HoraInicio.ToString("HH:mm"),
                    HoraFin = s.HoraFin.ToString("HH:mm"),
                    CupoDisponible = s.CupoDisponible

                }).ToList();

                return Ok(slotsDto);
            }
            catch (Exception ex) 
            {

                throw new Exception("Hubo un error al generaser los slots");
            
            }
        }
    }







}

