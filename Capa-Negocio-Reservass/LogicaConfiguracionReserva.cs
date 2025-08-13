using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Repositorio_Reservass.Clases;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Capa_Negocio_Reservass
{
    public class LogicaConfiguracionReserva
    {

        private readonly ConfiguracionReservaRepositorio repositorio;


        public LogicaConfiguracionReserva(ConfiguracionReservaRepositorio repositorio)
        {

            this.repositorio = repositorio;

        }




        public string crearConfiguracion(ConfiguracionReserva configuracion, string admin)
        {
            try
            {

                if (configuracion.Fecha < DateOnly.FromDateTime(DateTime.Now))
                    throw new Exception("La fecha no puede ser menor al dia actual");

                if (configuracion.CantidadEstaciones < 0)
                {
                    LogicaLogger.getInstancia().Error($"Fallo a crear configuracion por el admin:{admin}, no indico la cantidad de estaciones");
                    throw new Exception("La cantidad de estaciones debe ser positiva");
                }

                if (configuracion.DuracionCitas <= 0)
                {
                    LogicaLogger.getInstancia().Error($"Fallo a crear configuracion por el admin:{admin}, no indico la duracion de la cita");
                    throw new Exception("La duracion de las citas debe ser positiva y mayor que 0");
                }

                if (configuracion.HoraFin <= configuracion.HoraInicio)
                    throw new Exception("La hora de fin debe ser mayor a la hora inicio");

                var duracionTotal = configuracion.HoraFin.ToTimeSpan() - configuracion.HoraInicio.ToTimeSpan();

                if (duracionTotal.TotalMinutes < configuracion.DuracionCitas)
                    throw new Exception("El rango horario debe tener exactamente la diferencia de la duracion de la cita.");


                if (string.IsNullOrEmpty(configuracion.Turno))
                    throw new Exception("El campo turno es obligatorio");

                if (configuracion.Turno != "Matutino" && configuracion.Turno != "Vespertino")
                {
                    LogicaLogger.getInstancia().Error($"Fallo al crear configuracion el admin:{admin} no indico un valor correcto para el turno");
                    throw new Exception("El turno debe tener un valor correcto");
                }


                var horaMinMatutino = new TimeOnly(6, 0);
                var horaMaxMatutino = new TimeOnly(12, 0);

                var horaMinVespertino = new TimeOnly(13, 0);
                var horaMaxVespertino = new TimeOnly(18, 0);

                if (configuracion.Turno == "Matutino")
                {
                    if (configuracion.HoraInicio < horaMinMatutino || configuracion.HoraFin > horaMaxMatutino)
                    {
                        LogicaLogger.getInstancia().Error($"Fallo al crear configuracion el admin:{admin} no indico valores correcto para el horario matutino");
                        throw new Exception("El horario para el turno Matutino debe estar entre 6:00 y 12:00.");
                    }
                }
                else if (configuracion.Turno == "Vespertino")
                {
                    if (configuracion.HoraInicio < horaMinVespertino || configuracion.HoraFin > horaMaxVespertino)
                    {
                        LogicaLogger.getInstancia().Error($"Fallo al crear configuracion el admin:{admin} no indico valores correcto para el horario vesrpertino");
                        throw new Exception("El horario para el turno Vespertino debe estar entre 13:00 y 18:00.");
                    }
                }


                LogicaLogger.getInstancia().Info($"Configuracion creada exitosamente  por el admin:{admin}");
                return repositorio.crearConfiguracion(configuracion);
            }
            catch (Exception ex ) 
            {

                throw new Exception("Hubo un error al crearse la confiuracion " + ex.Message);
            
            
            }
        }



        public string ModificarConfiguracion(ConfiguracionReserva configuracion, string nombre) 
        {
            try
            {

                if (configuracion.Fecha < DateOnly.FromDateTime(DateTime.Now))
                    throw new Exception("La fecha no puede ser menor al dia actual");

                if (configuracion.CantidadEstaciones < 0)
                {
                    LogicaLogger.getInstancia().Error($"Fallo el modificar una estacion por el admin:{nombre} no indico la cantidad de estaciones");
                    throw new Exception("La cantidad de estaciones debe ser positiva");
                }

                if (configuracion.DuracionCitas <= 0)
                {
                    LogicaLogger.getInstancia().Error($"Fallo el modificar una estacion por el admin:{nombre} no indico la duracion de la cita");
                    throw new Exception("La duracion de las citas debe ser positiva y mayor que 0");
                }

                if (configuracion.HoraFin <= configuracion.HoraInicio)
                    throw new Exception("La hora de fin debe ser mayor a la hora inicio");

                var duracionTotal = configuracion.HoraFin.ToTimeSpan() - configuracion.HoraInicio.ToTimeSpan();

                if (duracionTotal.TotalMinutes < configuracion.DuracionCitas)
                    throw new Exception("El rango horario debe tener exactamente la diferencia de la duracion de la cita.");


                if (string.IsNullOrEmpty(configuracion.Turno))
                    throw new Exception("El campo turno es obligatorio");

                if (configuracion.Turno != "Matutino" && configuracion.Turno != "Vespertino")
                {
                    LogicaLogger.getInstancia().Error($"Fallo al modificar configuracion por el admin:{nombre} no indico valores correcto para los turnos");
                    throw new Exception("El turno debe tener un valor correcto");
                }

                var horaMinMatutino = new TimeOnly(6, 0);
                var horaMaxMatutino = new TimeOnly(12, 0);

                var horaMinVespertino = new TimeOnly(13, 0);
                var horaMaxVespertino = new TimeOnly(18, 0);

                if (configuracion.Turno == "Matutino")
                {
                    if (configuracion.HoraInicio < horaMinMatutino || configuracion.HoraFin > horaMaxMatutino)
                    {
                        LogicaLogger.getInstancia().Error($"Fallo al modificar configuracion por el admin:{nombre} no indico valores correcto para el horario del turno matutino");
                        throw new Exception("El horario para el turno Matutino debe estar entre 6:00 y 12:00.");
                    }
                }

                else if (configuracion.Turno == "Vespertino")
                {
                    if (configuracion.HoraInicio < horaMinVespertino || configuracion.HoraFin > horaMaxVespertino)
                    {
                        LogicaLogger.getInstancia().Error($"Fallo al modificar configuracion por el admin:{nombre} no indico valores correcto para el horario del turno vespertino");
                        throw new Exception("El horario para el turno Vespertino debe estar entre 13:00 y 18:00.");
                    }
                }


                LogicaLogger.getInstancia().Modificacion($"Configuracion actualizada por admin:{nombre} turno:{configuracion.Turno} hora final:{configuracion.HoraFin}");
                return repositorio.actualizarConfiguracion(configuracion);
            }
            catch (Exception ex)
            {

                throw new Exception("Hubo un error al modificar la configuracion " + ex.Message);


            }
        }



        public ConfiguracionReserva GetConfiguracion(DateOnly fecha, string turno,string nombre) 
        {
            try
            {

                if (fecha > DateOnly.FromDateTime(DateTime.Now))
                {
                    LogicaLogger.getInstancia().Error($"Fallo al consultar una configuracion el admin:{nombre} no indico una fecha correcta");
                    throw new ArgumentException("La fecha no puede ser mayor a la fecha actual");
                }

                if (turno != "Matutino" && turno != "Vespertino")
                {
                    LogicaLogger.getInstancia().Error($"Fallo al consultar una configuracion el admin:{nombre} no indico unt turno correcto");
                    throw new ArgumentException("Turno no valido");
                }


                LogicaLogger.getInstancia().Info($"configuracion consultada correctamente por admin:{nombre} turno:{turno} fecha:{fecha}");
                return repositorio.obtenerConfiguracion(fecha, turno);

            }catch (Exception ex)
            { 
                
                throw new Exception("Hubo un error al consultar la configuracion " + ex.Message); 
            
            
            }
        
        }




       


    }
}
