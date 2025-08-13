using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Negocio_Reservass.Models;
using Capa_Repositorio_Reservass.Clases;
using Microsoft.Identity.Client;

namespace Capa_Negocio_Reservass
{
    public class LogicaEstacion
    {

        private readonly EstacionRepositorio _estacion;



        public LogicaEstacion(EstacionRepositorio _estacion)
        {
        
            this._estacion = _estacion;
        
        
        }



        public string AgregarEstacion(Estacion estacion,string admin) 
        {

            try
            {
                if (estacion == null)
                {
                    LogicaLogger.getInstancia().Error($"Fallo al agregar nueva estacion por admin:{admin} no indico el nombre de la estacion");
                    throw new ArgumentNullException("No se indico una estacion para agregar");

                }



                var nuevaEstacion = new Estacione
                {

                    Nombre = estacion.Nombre,

                };

                LogicaLogger.getInstancia().Info($"Se agrego una nueva estacion por el admin:{admin}, llamada {nuevaEstacion}");
                return _estacion.agregarEstacion(nuevaEstacion);
            }
            catch (Exception ex) 
            {

                return "Hubo un error al agregar la estacion " + ex.Message;
            
            
            }
        
        
        }


        public string ModificarEstacion(Estacione estacion,string admin) 
        {
            try
            {
                if (estacion == null)
                {
                    LogicaLogger.getInstancia().Error($"Error al modificar estacion el admin:{admin} no indico cual estacion modificar");
                    throw new ArgumentNullException("No se indico una estacion para modificar");
                }

                if (estacion.Id < 0)
                {
                    LogicaLogger.getInstancia().Error($"Error al modificar estacion por el admin:{admin} no se encontro la estacion a modificar");
                    throw new ArgumentException("El id debe ser positivo");
                }


                LogicaLogger.getInstancia().Modificacion($"Estacion modificada exitosamente por admin:{admin}");
                return _estacion.ModificarEstacion(estacion);
            }
            catch (Exception ex) 
            {

                throw new Exception("Hubo un error al modificar la estacion" + ex.Message);
            
            }
        
        }



        public List<Estacione> obtenerEstaciones(string admin) 
        {
            try
            {   

               var estaciones = _estacion.ObtenerEstaciones();

                if (estaciones == null)
                {

                    LogicaLogger.getInstancia().Error($"Fallo al consultar las estaciones el admin:{admin} no encontro estaciones registrada");
                    throw new Exception("No hay estaciones para registrar");

                }


                LogicaLogger.getInstancia().Info($"El admin '{admin}' consulto sastifactoriamente la estaciones existente");
                return estaciones;
            }
            catch (Exception ex) 
            {

                throw new Exception("Hubo un error al consultas la estaciones" + ex.Message);
            
            }
        
        }     



    }
}
