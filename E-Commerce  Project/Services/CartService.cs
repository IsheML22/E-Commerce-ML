using E_Commerce_Project.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace E_Commerce_Project.Services
{
    public class CartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "Cart";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        // ✅ Obtener carrito
        public List<CartItem> GetCart()
        {
            var cart = Session.GetObject<List<CartItem>>(SessionKey);
            return cart ?? new List<CartItem>();
        }

        // ✅ Agregar producto
        public void AddToCart(Producto producto)
        {
            var cart = GetCart();

            // Busca si el producto ya existe
            var existing = cart.FirstOrDefault(p => p.ProductoId == producto.Id);
            if (existing != null)
            {
                existing.Cantidad++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductoId = producto.Id,
                    Producto = new Producto
                    {
                        Id = producto.Id,
                        Nombre = producto.Nombre,
                        Descripcion = producto.Descripcion,
                        Precio = producto.Precio,
                        ImagenUrl = producto.ImagenUrl
                    },
                    Cantidad = 1
                });
            }

            SaveCart(cart);
        }

        // ✅ Guardar carrito
        private void SaveCart(List<CartItem> cart)
        {
            Session.SetObject(SessionKey, cart);
            Session.SetInt32("CartCount", cart.Sum(c => c.Cantidad));
        }

        // ✅ Incrementar cantidad
        public void IncreaseQuantity(int productoId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(p => p.ProductoId == productoId);
            if (item != null)
            {
                item.Cantidad++;
                SaveCart(cart);
            }
        }

        // ✅ Disminuir cantidad
        public void DecreaseQuantity(int productoId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(p => p.ProductoId == productoId);
            if (item != null)
            {
                item.Cantidad--;
                if (item.Cantidad <= 0)
                    cart.Remove(item);
                SaveCart(cart);
            }
        }

        // ✅ Eliminar producto
        public void RemoveFromCart(int productoId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(p => p.ProductoId == productoId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
        }

        // ✅ Vaciar carrito
        public void ClearCart()
        {
            Session.Remove(SessionKey);
            Session.Remove("CartCount");
        }

        // ✅ Total del carrito
        public decimal GetCartTotal()
        {
            return GetCart().Sum(c => c.Subtotal);
        }

        // ✅ Cantidad de ítems
        public int GetCartCount()
        {
            return GetCart().Sum(c => c.Cantidad);
        }
    }

    // 🔧 Métodos de extensión JSON para sesión
    public static class SessionExtensions
    {
        public static void SetObject(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
