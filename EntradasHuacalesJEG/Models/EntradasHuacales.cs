namespace EntradasHuacalesJEG.Models;
using System.ComponentModel.DataAnnotations;

public class EntradasHuacales
{
    [Key]
    public int EntradaId { get; set; }

    [Required(ErrorMessage = "La Fecha es obligatoria")]
    public DateTime Fecha { get; set; } = DateTime.Now; 

    [Required(ErrorMessage = "El Nombre del Cliente es obligatorio")]
    public string NombreCliente { get; set; } = string.Empty; 

    [Required(ErrorMessage = "La Cantidad es obligatoria")]
    public int Cantidad { get; set; }

    [Required(ErrorMessage = "El Precio es obligatorio")]
    [Range(0, double.MaxValue, ErrorMessage = "El Precio tiene que ser mayor a 0")]
    public double Precio { get; set; }

    public ICollection<EntradasHuacalesDetalle> Detalle { get; set;} = new List<EntradasHuacalesDetalle>();
}
