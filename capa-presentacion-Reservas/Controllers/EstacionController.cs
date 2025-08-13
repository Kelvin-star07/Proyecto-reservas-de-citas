using System.Security.Claims;
using Capa_Datos_Reservas;
using Capa_Negocio_Reservass;
using Capa_Negocio_Reservass.Models;
using capa_presentacion_Reservas.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace capa_presentacion_Reservas.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EstacionController : ControllerBase
    {

        private readonly LogicaEstacion logicaEstacion;





        public EstacionController(LogicaEstacion logicaEstacion)
        {

            this.logicaEstacion = logicaEstacion;

        }


        [HttpPost("Agregar-Estacion")]
        public string AgregarEstacion(EstacionDTO estacion)
        {


            try
            {
                var nombre = User.FindFirstValue("Nombre");
                if (nombre == null) {
                    throw new Exception("Hubo un error al confirmar el nombre del admin");
                }
              



                var _estacion = new Estacion
                {

                    Nombre = estacion.Nombre,


                };


                return logicaEstacion.AgregarEstacion(_estacion,nombre);

            }
            catch (Exception ex)
            {

                throw new Exception("Hubo un error  al agregar la estacion " + ex.Message);

            }




        }



        [HttpPut("Modificar-estacion")]
        public string ModificarEstacion(EstacionDTO estacion)
        {
            try
            {

                var nombre = User.FindFirstValue("Nombre");
                if (nombre == null)
                {
                    throw new Exception("Hubo un error al confirmar el nombre del admin");
                }



                var estacionEditada = new Estacione
                {

                    Id = estacion.Id,
                    Nombre = estacion.Nombre



                };

                return logicaEstacion.ModificarEstacion(estacionEditada, nombre);



            }
            catch (Exception ex)
            {



                throw new Exception("Hubo un error al editar la estacion " + ex.Message);




            }




        }



        [HttpGet("Obtener-estaciones")]
        public List<Estacione> obtenerEstaciones()
        {
            try
            {

                var nombre = User.FindFirstValue("Nombre");
                if (nombre == null)
                {
                    throw new Exception("Hubo un error al confirmar el nombre del admin");
                }




                return logicaEstacion.obtenerEstaciones(nombre);

            }
            catch (Exception ex) 
            {

                throw new Exception("Hubo un error al obtener la estaciones " + ex.Message);
            
            } 
        
               
        }

    }
}
