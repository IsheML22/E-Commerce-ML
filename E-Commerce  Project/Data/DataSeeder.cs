using E_Commerce_Project.Models;

namespace E_Commerce_Project.Data
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Productos.Any())
            {
                var productos = new List<Producto>
                {
                    new Producto
                    {
                        Nombre = "Panel Solar 300W",
                        Descripcion = "Panel solar monocristalino de alta eficiencia.",
                        Precio = 450000,
                        ImagenUrl = "https://picsum.photos/400/300?random=1",
                        Categoria = "Energía",
                        Stock = 10
                    },
                    new Producto
                    {
                        Nombre = "Inversor Solar 5000W",
                        Descripcion = "Convierte la energía solar en corriente alterna.",
                        Precio = 2500000,
                        ImagenUrl = "https://picsum.photos/400/300?random=2",
                        Categoria = "Energía",
                        Stock = 5
                    },
                    new Producto
                    {
                        Nombre = "Batería de Litio 12V",
                        Descripcion = "Almacena energía para uso nocturno.",
                        Precio = 1200000,
                        ImagenUrl = "https://picsum.photos/400/300?random=3",
                        Categoria = "Energía",
                        Stock = 8
                    },
                    new Producto
                    {
                        Nombre = "Controlador de Carga",
                        Descripcion = "Regula el flujo de energía entre el panel y la batería.",
                        Precio = 350000,
                        ImagenUrl = "https://picsum.photos/400/300?random=4",
                        Categoria = "Accesorios",
                        Stock = 15
                    }
                };

                context.Productos.AddRange(productos);
                context.SaveChanges();
            }
        }
    }
}
