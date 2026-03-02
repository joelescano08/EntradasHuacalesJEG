using System.ComponentModel.DataAnnotations;

namespace EntradasHuacalesJEG.Models
{
    public class TiposHuacales
    {
        [Key]
        public int TipoId { get; set; }



        [Required(ErrorMessage = "La Descripción es obligatoria")]
        [MaxLength(100, ErrorMessage = "La Descripción no debe pasar de 100 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "La Existencia no puede ser negativa")]
        public int Existencia { get; set; }

        public ICollection<EntradasHuacalesDetalle> Detalles { get; set;} = new List<EntradasHuacalesDetalle>();
    }
}
