using System.ComponentModel.DataAnnotations;

namespace EntradasHuacalesJEG.Models
{
    public class EntradasHuacalesDetalle
    {
        [Key] 
        public int DetalleId { get; set; }

        //esta llave foranea hacia EntradasHuacales
        public int EntradaId { get; set; }

        // y esta va a tiposHuacales
        public int TipoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La Cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El Precio debe ser mayor o igual a 0")]
        public double Precio { get; set; }
        public EntradasHuacales EntradasHuacales { get; set; } = null!;
        public TiposHuacales TiposHuacales { get; set; } = null!;
    }
}
