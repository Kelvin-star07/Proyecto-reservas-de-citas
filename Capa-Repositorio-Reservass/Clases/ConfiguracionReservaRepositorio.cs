using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Repositorio_Reservass.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Capa_Repositorio_Reservass.Clases
{
    public class ConfiguracionReservaRepositorio : IConfiguracionReservaRepositorio
    {
        private readonly ReservasCitasContext _Context;



        public ConfiguracionReservaRepositorio(ReservasCitasContext _Context) 
        {
        
            this._Context = _Context;
        
        
        }


        public string actualizarConfiguracion(ConfiguracionReserva reserva)
        {

            _Context.ConfiguracionReservas.Entry(reserva).State = EntityState.Modified;
            _Context.SaveChanges();

            return "Cofiguracion actualizada correctamente";

        }

        public string crearConfiguracion(ConfiguracionReserva configuracion)
        {
           
            _Context.ConfiguracionReservas.Add(configuracion);  
            _Context.SaveChanges();
             return "Cofiguracion creada exitosamente";

        }



        public ConfiguracionReserva obtenerConfiguracion(DateOnly fecha, string turno)
        {


            var configuracion = _Context.ConfiguracionReservas.FirstOrDefault(x => x.Fecha == fecha && x.Turno == turno);



            return configuracion;
            

        }

    }
}
