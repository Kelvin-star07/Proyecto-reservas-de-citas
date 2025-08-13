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
    public class EstacionRepositorio : IEstacionRepositorio
    {

        private readonly ReservasCitasContext context;



        public EstacionRepositorio(ReservasCitasContext context) 
        {
            
           this.context = context;
        }


        public string agregarEstacion(Estacione estacion)
        {
            try
            {
                context.Estaciones.Add(estacion);
                context.SaveChanges();

                return "Estacion agregada correctamente";
            }
            catch (Exception ex) 
            {
            
                  return "Hubo un error al agregar la estacion " + ex.Message;  
            
            
            }

        }



        public string ModificarEstacion(Estacione estacion)
        {
            try
            {
               

                context.Estaciones.Entry(estacion).State = EntityState.Modified;
                context.SaveChanges();

                return "Estación modificada correctamente";

            }
            catch (Exception ex) 
            {

                return "Hubo un error al modificar la estacion " + ex.Message;
            
            
            }

        }




        public List<Estacione> ObtenerEstaciones()
        {
            try
            {
                return context.Estaciones.ToList();
            }
            catch (Exception ex) 
            {
               
                 throw new Exception("hubo un error al obtener la estaciones");
            
            }

        }
    }

}
