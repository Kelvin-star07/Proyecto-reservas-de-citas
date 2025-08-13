using System.Security.Claims;
using Capa_Negocio_Reservass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace capa_presentacion_Reservas.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LeerLoggerController : ControllerBase
    {

       




        [HttpGet("ver-Log")]
        public string LeerLogger() 
        {
            try
            {
                var admin = User.FindFirstValue("Nombre");
                if (admin == null) {
                    throw new Exception("Hubo un error al consultar el nombre del admin");
                
                }


                return LogicaConsultarLogger.LeerLogg(admin);  

            }
            catch (Exception ex) 
            {

                throw new Exception("Hubo un error al intentar leer el log " + ex.Message);
            
            }
     
        }







    }
}
