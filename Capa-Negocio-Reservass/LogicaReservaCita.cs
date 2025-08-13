using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Negocio_Reservass.Models;
using Capa_Repositorio_Reservass.Clases;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Capa_Negocio_Reservass
{
    public class LogicaReservaCita
    {



        private readonly ReservasCitasRepositorio reserva;
        private readonly RegistroUsuarioRepositorio usuario;
        private readonly LogicaEnvioGmail envioGmail;
        private readonly LogicageneracionSlots _slots;



        public LogicaReservaCita(ReservasCitasRepositorio reserva, RegistroUsuarioRepositorio usuario, LogicageneracionSlots slots)
        {

            this.reserva = reserva;
            this.usuario = usuario;
            envioGmail = new LogicaEnvioGmail();
            this._slots = slots;
        }



        public async Task<string> ReservarCita(string correo, string nombre, int idUsuario, ReservaCitaModel reservaModel)
        {
            try
            {
                if (string.IsNullOrEmpty(reservaModel.Turno))
                    throw new ArgumentException("El campo turno no puede estar vacío");

                if (reservaModel.Turno != "Matutino" && reservaModel.Turno != "Vespertino")
                    throw new ArgumentException("El turno debe ser válido");

                if (reservaModel.Fecha < DateOnly.FromDateTime(DateTime.Now))
                    throw new ArgumentException("La fecha no puede ser menor a la fecha actual");

                if (reserva.CitaActiva(idUsuario, reservaModel.Fecha))
                {
                    LogicaLogger.getInstancia().Warning($"Usuario {nombre} intento reservar una cita {reservaModel.Fecha} con una cita activa");
                    throw new ArgumentException("Ya tiene una reserva activa");

                };


                var config = reserva.obtenerConfiguracionPorTurno(reservaModel.Fecha, reservaModel.Turno);
                if (config == null)
                    throw new ArgumentException("Configuración no encontrada");



                var slotsDisponibles = _slots.GenerarSlots(reservaModel.Fecha, reservaModel.Turno);

                var slotSeleccionado = slotsDisponibles
                    .FirstOrDefault(s => s.HoraInicio.ToString("HH:mm") == reservaModel.Hora.ToString("HH:mm"));

                if (slotSeleccionado == null)
                    throw new ArgumentException("El horario seleccionado no es válido.");


                if (slotSeleccionado.CupoDisponible <= 0)
                    throw new ArgumentException("No hay cupos para ese horario.");

                if (slotSeleccionado.HoraInicio < TimeOnly.FromDateTime(DateTime.Now))
                    throw new Exception("La hora ya esta pasada, elije un horario a futuro");


                var horaInicioSlot = slotSeleccionado.HoraInicio;



                var reservasSlot = reserva.contarReservasPorSlot(reservaModel.Fecha, horaInicioSlot, reservaModel.Turno);
                if (reservasSlot >= config.CantidadEstaciones)
                {
                    LogicaLogger.getInstancia().Warning($"Usuario {nombre} intento reservar un cupo con hario lleno {DateTime.Now}");
                    throw new ArgumentException("No hay cupos para ese horario");
                };


                var estacionesOcupadas = reserva.obtenerEstacionesOcupadas(reservaModel.Fecha, horaInicioSlot, reservaModel.Turno);
                var todasLasEstaciones = reserva.obtenerTodasLasEstaciones();

                var estacionLibre = todasLasEstaciones.FirstOrDefault(e => !estacionesOcupadas.Contains(e.Id));
                if (estacionLibre == null)
                    throw new ArgumentException("No hay estaciones libres");


                var nuevaReserva = new ReservaCita
                {
                    IdEstacion = estacionLibre.Id,
                    IdUsuario = idUsuario,
                    Turno = reservaModel.Turno,
                    Hora = horaInicioSlot,
                    Fecha = reservaModel.Fecha
                };

                reserva.ReservarCita(nuevaReserva);

                await envioGmail.EnviarGmail(nombre, correo, reservaModel);
                LogicaLogger.getInstancia().Info($"Usuario {nombre} reservo una cita para {nuevaReserva.Fecha} (turno:{nuevaReserva.Turno})");
                return "Reserva registrada correctamente";
            }
            catch (Exception ex)
            {

                LogicaLogger.getInstancia().Error($"Hubo un error al registrar una reserva por {nombre} para {reservaModel.Fecha} ");
                return "Hubo un error al registrar la reserva: " + ex.Message;
            }
        }









        public ReservaCita GetReservaCita(int IdUsuario, string nombre)
        {

            try
            {


                if (IdUsuario < 0)
                    throw new ArgumentException("El id no puede ser negativo");

                var cita = reserva.GetReservaCita(IdUsuario);



                if (cita == null)
                {
                    LogicaLogger.getInstancia().Error($"Fallo al consultar reserva por usuario {nombre} no tenia cita");
                    throw new ArgumentException("No tiene cita reservada");
                }

                LogicaLogger.getInstancia().Info($"El usuario {nombre} consulto su cita en fecha: {DateTime.Now}");
                return cita;
            }
            catch (Exception ex)
            {


                throw new Exception("Hubo un error al obtener la consulta" + ex.Message);

            }

        }




    }

}

