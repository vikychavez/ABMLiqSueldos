namespace ABMLiqSueldos.Models
{
    public class Usuarios
    {
        public int Idusuario { get; set; }
        public int Legajo { get; set; }

        public string Usuario { get; set; }
        public int? Privilegio { get; set; }

        public byte Activo { get; set; }
    }
}
