namespace KioscoAPI.Models
{
    public class AppConfig
    {
        public int Id { get; set; }

        public string NombreNegocio { get; set; }

        // SVG como texto
        public string LogoSvg { get; set; }

        public string ColorPrimario { get; set; }
        public string ColorSecundario { get; set; }
    }

}
