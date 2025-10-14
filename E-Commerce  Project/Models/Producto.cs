using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Project.Models
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        // ✅ Precio sin límite y con precisión de dos decimales
        [Range(0, 9999999999, ErrorMessage = "El precio debe ser positivo.")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = true)]
        public decimal Precio { get; set; }


        [StringLength(255)]
        public string ImagenUrl { get; set; } = string.Empty;

        [StringLength(50)]
        public string Categoria { get; set; } = string.Empty;

        public int Stock { get; set; }
    }
}
