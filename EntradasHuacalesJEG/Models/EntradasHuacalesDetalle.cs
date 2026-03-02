using System.ComponentModel.DataAnnotations;

namespace EntradasHuacalesJEG.Models
{
    public class EntradasHuacalesDetalle
    {
        [Key] 
        public int DetalleId { get; set; }

        // esta es la llave foraanea a la tabla EntradasHuacales.
        public int EntradaId { get; set; }

        // y esta hacia hacia TiposHuacales.
        public int TipoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La Cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El Precio debe ser mayor o igual a 0")]
        public double Precio { get; set; }


        public EntradasHuacales Entrada { get; set; } = null!;
        public TiposHuacales Tipo { get; set; } = null!;
    }
}
