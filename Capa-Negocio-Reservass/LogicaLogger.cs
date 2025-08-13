using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Negocio_Reservass
{
    public class LogicaLogger
    {


        private readonly static string ruta = "C:\\Users\\LENOVO\\OneDrive\\Documentos" +
                                               "\\code\\excepsiones.cs\\asp.net wed api\\" +
                                                "capa-presentacion-Reservas\\LoggTXT.txt";
        private readonly static object _lockControl = new object();



        public static void Error(string mensaje) 
        {

            EscribirLogg("Error",mensaje);
        
        }



        public static void Info(string mensaje) 
        {

            EscribirLogg("Info",mensaje);
        
        }



        public static void Modificacion(string mensaje)
        {

            EscribirLogg("Modificacion",mensaje);
        
        }


        public static void Warning(string mensaje) 
        {
            EscribirLogg("Warning",mensaje);
        
        }
       


        private static void  EscribirLogg(string tipo,string mensaje) 
        {

            lock (_lockControl) {

                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string actividad = $"{date} ---> {tipo}:{mensaje}";
                File.AppendAllText(ruta,actividad+Environment.NewLine);
            }
       
        }

    }
}
