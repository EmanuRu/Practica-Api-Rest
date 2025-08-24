using System.ComponentModel.DataAnnotations;

namespace Probando_Api_Rest.Models
{
    public class Producto
    {
        public int ID { get; set; }
        [Required]
        public string Nombre { get; set; } = "";
        [Required]
        public Decimal Precio { get; set; }
    }
}
