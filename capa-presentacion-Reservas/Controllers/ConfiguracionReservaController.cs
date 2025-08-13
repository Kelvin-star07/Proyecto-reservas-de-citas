using System.Globalization;
using System.Security.Claims;
using Capa_Datos_Reservas;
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
    public class ConfiguracionReservaController : ControllerBase
    {
        private readonly LogicaConfiguracionReserva logica;


        public ConfiguracionReservaController(LogicaConfiguracionReserva logica) 
        {
        
             this.logica = logica;
        
        
        }


        [HttpPost("Crear-configuracion")]
        public string CrearConfiguracion([FromBody] ConfiguracionReservaDTO dto) 
        {
            try
            {
                var nombre = User.FindFirstValue("Nombre");
                if (string.IsNullOrEmpty(nombre))
                    throw new Exception("Error al encontral el nombre del admin");



                var _modificacion = new ConfiguracionReserva
                {

                    Fecha = dto.Fecha,
                    Turno = dto.Turno,
                    HoraInicio = TimeOnly.ParseExact(dto.HoraInicio, "HH:mm", CultureInfo.InvariantCulture),
                    HoraFin = TimeOnly.ParseExact(dto.HoraFin, "HH:mm", CultureInfo.InvariantCulture),
                    DuracionCitas = dto.DuracionCitas,
                    CantidadEstaciones = dto.CantidadEstaciones


                };

                return logica.crearConfiguracion(_modificacion,nombre);    

            }
            catch (Exception ex) 
            {

                return "Hubo un error al crear la configuracion " + ex.Message;
            
            }
        
        }



        [HttpPut("Modificar-configuracion")]
        public string ModificarConfiguracion([FromBody] ConfiguracionReservaDTO dTO) 
        {
            try
            {
                var nombre = User.FindFirstValue("Nombre");
                if (string.IsNullOrEmpty(nombre))
                    throw new Exception("Error al encontral el nombre del admin");


                var _modificacion = new ConfiguracionReserva
                {
                    Id = dTO.Id,
                    Fecha = dTO.Fecha,
                    Turno = dTO.Turno,
                    HoraInicio = TimeOnly.ParseExact(dTO.HoraInicio, "HH:mm", CultureInfo.InvariantCulture),
                    HoraFin = TimeOnly.ParseExact(dTO.HoraFin, "HH:mm", CultureInfo.InvariantCulture),
                    DuracionCitas = dTO.DuracionCitas,
                    CantidadEstaciones = dTO.CantidadEstaciones

                };



                return logica.ModificarConfiguracion (_modificacion,nombre);   
            }
            catch (Exception ex) 
            {

                return "Hubo un error al modificar la configuracion " + ex.Message;
            
            }
             
        }



        [HttpGet("Obtener-configuracion")]
        public  ActionResult<ConfiguracionReservaDTO> GetConfiguracion(DateOnly fecha, string turno)
        {

            try
            {

                var nombre = User.FindFirstValue("Nombre");
                if (string.IsNullOrEmpty(nombre))
                    throw new Exception("Error al encontral el nombre del admin");


                var configuracion = logica.GetConfiguracion(fecha,turno,nombre);


                var config = new ConfiguracionReservaDTO
                {     
                    Id = configuracion.Id,  
                    Fecha = configuracion.Fecha,
                    Turno = configuracion.Turno,
                    HoraInicio = configuracion.HoraInicio.ToString("HH:mm"),
                    HoraFin = configuracion.HoraFin.ToString("HH:mm"),
                    DuracionCitas = configuracion.DuracionCitas,
                    CantidadEstaciones = configuracion.CantidadEstaciones

                };


                return Ok(config);

            }
            catch (Exception ex) 
            {
            
                  return BadRequest(ex.Message);
                
            
            }
        
        }

    }







}

