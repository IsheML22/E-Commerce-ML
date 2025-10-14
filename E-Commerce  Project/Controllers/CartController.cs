using Microsoft.AspNetCore.Mvc;
using E_Commerce_Project.Models;
using Newtonsoft.Json;
using E_Commerce_Project.Data; // 👈 necesario para acceder al contexto de BD

namespace E_Commerce_Project.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context; // 👈 se inyecta el contexto
        private const string SessionKey = "Cart";

        // 🔹 Constructor con inyección del contexto
        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // 🛒 Obtener carrito actual
        private List<CartItem> GetCart()
        {
            var session = HttpContext.Session.GetString(SessionKey);
            return session == null
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(session) ?? new List<CartItem>();
        }

        // 💾 Guardar carrito en sesión
        private void SaveCart(List<CartItem> cart)
        {
            var sessionData = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(SessionKey, sessionData);
        }

        // ✅ Mostrar carrito
        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(c => c.Subtotal);
            return View(cart);
        }

        // ➕ Agregar producto (MODIFICADO para cargar datos desde la base de datos)
        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            var cart = GetCart();

            // ✅ Busca el producto directamente en la base de datos
            var producto = _context.Productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                TempData["Error"] = "Producto no encontrado.";
                return RedirectToAction("Index", "Productos");
            }

            // Verifica si ya está en el carrito
            var existingItem = cart.FirstOrDefault(c => c.ProductoId == id);

            if (existingItem != null)
            {
                existingItem.Cantidad++;
            }
            else
            {
                // Agrega el producto completo al carrito
                cart.Add(new CartItem
                {
                    ProductoId = id,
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

            // Guarda cambios en sesión
            SaveCart(cart);
            HttpContext.Session.SetString("CartCount", cart.Sum(c => c.Cantidad).ToString());

            return RedirectToAction("Index");
        }

        // ➕ Aumentar cantidad
        [HttpPost]
        public IActionResult IncreaseQuantity(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductoId == id);

            if (item != null)
            {
                item.Cantidad++;
                SaveCart(cart);
                HttpContext.Session.SetString("CartCount", cart.Sum(c => c.Cantidad).ToString());
            }

            return RedirectToAction("Index");
        }

        // ➖ Disminuir cantidad
        [HttpPost]
        public IActionResult DecreaseQuantity(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductoId == id);

            if (item != null)
            {
                item.Cantidad--;
                if (item.Cantidad <= 0)
                    cart.Remove(item);

                SaveCart(cart);
                HttpContext.Session.SetString("CartCount", cart.Sum(c => c.Cantidad).ToString());
            }

            return RedirectToAction("Index");
        }

        // ❌ Eliminar producto del carrito
        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductoId == id);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
                HttpContext.Session.SetString("CartCount", cart.Sum(c => c.Cantidad).ToString());
            }

            return RedirectToAction("Index");
        }

        // 🧹 Vaciar carrito
        [HttpPost]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(SessionKey);
            HttpContext.Session.Remove("CartCount");
            return RedirectToAction("Index");
        }
    }
}
