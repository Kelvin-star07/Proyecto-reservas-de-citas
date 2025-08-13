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

        private static LogicaLogger? Instacia = null;


        private LogicaLogger() { }


        public static LogicaLogger getInstancia()
        {

            if (Instacia == null)
            {

                lock (_lockControl)
                {

                    if (Instacia == null)
                    {

                        Instacia  = new LogicaLogger();

                         


                    }

                }

            }

            return Instacia;
        }




        public  void Error(string mensaje)
        {

            EscribirLogg("Error", mensaje);

        }



        public void Info(string mensaje)
        {

            EscribirLogg("Info", mensaje);

        }



        public  void Modificacion(string mensaje)
        {

            EscribirLogg("Modificacion", mensaje);

        }


        public  void Warning(string mensaje)
        {
            EscribirLogg("Warning", mensaje);

        }



        private  void EscribirLogg(string tipo, string mensaje)
        {

            lock (_lockControl)
            {

                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string actividad = $"{date} ---> {tipo}:{mensaje}";
                File.AppendAllText(ruta, actividad + Environment.NewLine);
            }

        }

    }
}
