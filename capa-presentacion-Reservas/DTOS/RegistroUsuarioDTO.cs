namespace capa_presentacion_Reservas.DTOS
{
    public class RegistroUsuarioDTO
    {
      
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public int Edad { get; set; }
        public string Cedula { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Contraseña { get; set; } = null!;
        public string Sexo { get; set; } = null!;
        public int Dia { get; set; }
        public int Mes { get; set; }
        public int Año { get; set; }
     


    }
}
