using System.Globalization;
using System.Security.Claims;
using Capa_Datos_Reservas;
using Capa_Negocio_Reservass;
using Capa_Negocio_Reservass.Models;
using capa_presentacion_Reservas.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace capa_presentacion_Reservas.Controllers
{    
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReservaCitaController : ControllerBase
    {


        private readonly LogicaReservaCita logicaReserva;
      


        public ReservaCitaController(LogicaReservaCita logicaReserva) 
        {
            
              
            this.logicaReserva = logicaReserva;
           
        
      
        }

       
       
        [HttpPost("Registra-Reserva")]
        public async Task<IActionResult> ReservarCita(ReservaCitaDTO dTO) 
        {
            try
            {      

                var correo = User.FindFirstValue("Correo");
                if (string.IsNullOrEmpty(correo))
                    return Unauthorized("correo no encontrado");

                var nombre = User.FindFirstValue("Nombre");
                if (string.IsNullOrEmpty(nombre))
                    return Unauthorized("nombre de usuario no encontrado");


                var idUsuarioString = User.FindFirstValue("id");
                if (string.IsNullOrEmpty(idUsuarioString))
                    return Unauthorized("Usuario no autenticado");

                int idUsuario = int.Parse(idUsuarioString);


                var reservaCompleta = new ReservaCitaModel
                {
                    Fecha = dTO.Fecha,
                    Turno = dTO.Turno,
                    Hora = TimeOnly.ParseExact(dTO.Hora, "HH:mm", CultureInfo.InvariantCulture)

                };


                var reserva = await logicaReserva.ReservarCita(correo, nombre, idUsuario, reservaCompleta);

                return Ok(reserva);

                
            }
            catch (Exception ex)
            {
               
                throw new Exception("hubo un error al reservar la cita " + ex.Message);

            }
       
        }


      
        [HttpGet("Ver-mi-Reserva")]
        public ReservaCita GetReservaCita()
        {
            try
            {
                var idUsuarioString = User.FindFirstValue("id");

                var Usuario = User.FindFirstValue("Nombre");
                if (string.IsNullOrEmpty(Usuario))
                    throw new Exception("El nombre de usuario no existe");

                int idUsuario = Convert.ToInt32(idUsuarioString);


                var cita = logicaReserva.GetReservaCita(idUsuario,Usuario);
      
                return cita;

            }
            catch (Exception ex) 
            {

                throw new ArgumentException("Hubo un error al consultar la cita " + ex.Message);  
             
            }
        
        
        
        
        }








    }
}
