using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Project.Models
{
    public class CartItem
    {
        [Required]
        public int ProductoId { get; set; }

        [Required]
        public Producto Producto { get; set; } = new Producto();

        [Range(1, 1000, ErrorMessage = "La cantidad debe ser al menos 1.")]
        public int Cantidad { get; set; } = 1;

        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Subtotal => Math.Round(Producto.Precio * Cantidad, 0);

        // 👇 Propiedades de conveniencia para que la vista las use directamente
        public string Nombre => Producto?.Nombre ?? "";
        public string Descripcion => Producto?.Descripcion ?? "";
        public decimal Precio => Producto?.Precio ?? 0;
        public string ImagenUrl => Producto?.ImagenUrl ?? "";
    }
}
