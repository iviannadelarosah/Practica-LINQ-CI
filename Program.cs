using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P4_U4_CSHARPINTERMEDIO_IDLRH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            List<Producto> productos = new List<Producto>();

            string[] nombres = { "Laptop", "Celular", "Tablet", "Teclado", "Mouse", "CPU", "Memoria RAM", "Impresora", "Fotocopiadora", "Monitor", "Audífono", "Micrófono", "GoPro" };
            string[] categorias = { "Electrónica", "General", "Oficina", "Accesorios", "Gaming", "Audio", "Almacenamiento" };
            string[] descripciones = { "Pantalla Led", "Cancelación de ruido exterior", "HD-Ultra 4k", "RGB", "Intel CORE 5", "Doble pantalla" };
            for (int i = 1; i <= 50; i++)
            {
                Producto producto = new Producto
                {
                    Id = i,
                    Nombre = nombres[random.Next(nombres.Length)],
                    Descripcion = descripciones[random.Next(descripciones.Length)],
                    Precio = Math.Round((decimal)(random.NextDouble() * 1000), 2),
                    Stock = random.Next(1, 100),
                    Categoria = categorias[random.Next(categorias.Length)],
                    FechaCreacion = new DateTime(random.Next(2000, 2027), random.Next(1, 13), random.Next(1, 30))
                };
                productos.Add(producto);
            }

            //// 1. Obtener todos los productos de la lista.
            //var todos = productos.ToList();
            //Console.Write("Todos los productos:\n");
            //MostrarProductos(productos);

            //// 2. Obtener los nombres de todos los productos.
            //var nombresProductos = productos.Select(p => p.Nombre).ToList();
            //Console.WriteLine("Nombres de los productos:\n");
            //foreach (var nombre in nombresProductos)
            //{
            //    Console.WriteLine(nombre);
            //}

            //// 3. Obtener los productos cuyo precio sea mayor a 500.
            //var altoCosto = productos.Where(p => p.Precio > 500).ToList();
            //Console.Write("Productos con precio mayor a 500:\n");
            //MostrarProductos(altoCosto);

            //// 4. Obtener los productos con stock menor a 10.
            //var bajoStock = productos.Where(p => p.Stock < 10).ToList();
            //Console.Write("Productos con stock menor a 10:\n");
            //MostrarProductos(bajoStock);

            //// 5. Obtener los productos de la categoría "Electrónica".
            //var electronica = productos.Where(p => p.Categoria == "Electrónica").ToList();
            //Console.Write("Productos de la categoría Electrónica:\n");
            //MostrarProductos(electronica);

            //// 6. Obtener los productos cuyo nombre comience con la letra 'L'.
            //var letraL = productos.Where(p => p.Nombre.StartsWith("L")).ToList();
            //Console.Write("Productos que comienzan con la letra L:\n");
            //MostrarProductos(letraL);

            //// 7. Obtener los productos cuyo precio esté entre 100 y 500.
            //var rangoPrecio = productos.Where(p => p.Precio >= 100 && p.Precio <= 500).ToList();
            //Console.Write("Productos en el rango de 100 a 500 pesos:\n");
            //MostrarProductos(rangoPrecio);

            // 8. Obtener los productos ordenados por precio ascendente.
            //var ordenAscendentePrecio = productos.OrderBy(p => p.Precio).ToList();
            //Console.Write("Productos ordenados de forma ascendente en base al precio:\n");
            //MostrarProductos(ordenAscendentePrecio);

            // 9. Obtener los productos ordenados por precio descendente.
            //var ordenDescendentePrecio = productos.OrderByDescending(p => p.Precio).ToList();
            //Console.Write("Productos ordenados de forma descendente en base al precio:\n");
            //MostrarProductos(ordenDescendentePrecio);

            // 10. Obtener los productos ordenados por nombre en orden alfabético.
            //var ordenAlfabeticoNombre = productos.OrderBy(p => p.Nombre).ToList();
            //Console.Write("Productos ordenados de forma ascendente en base al nombre:\n");
            //MostrarProductos(ordenAlfabeticoNombre);

            // 11. Obtener los productos ordenados por stock de mayor a menor.
            //var ordenDescendenteStock = productos.OrderByDescending(p => p.Stock).ToList();
            //Console.Write("Productos ordenados de forma descendente en base al stock:\n");
            //MostrarProductos(ordenDescendenteStock);

            // 12. Obtener los primeros 5 productos más caros.
            //var primeros5caros = productos.OrderByDescending(p => p.Precio).Take(5).ToList();
            //Console.Write("Los 5 productos más caros:\n");
            //MostrarProductos(primeros5caros);

            // 13. Obtener los 10 productos con menor stock.
            //var primeros10menorStock = productos.OrderBy(p => p.Stock).Take(10).ToList();
            //Console.Write("Los 10 productos con menor stock:\n");
            //MostrarProductos(primeros10menorStock);

            // 14. Obtener la cantidad total de productos en la lista.
            //var productosTotal = productos.Count();
            //Console.WriteLine($"Cantidad total de productos en la lista: {productosTotal}");

            // 15. Obtener la suma de todos los precios de los productos.
            //var precioTotal = productos.Sum(p => p.Precio);
            //Console.WriteLine($"El precio total de todos los productos: {precioTotal}");

            // 16. Obtener el precio promedio de los productos.
            //var precioPromedio = productos.Average(p => p.Precio);
            //Console.WriteLine($"El precio promedio de los productos: {precioPromedio}");

            // 17. Obtener el producto más caro.
            //var productoMasCaro = productos.OrderByDescending(p => p.Precio).FirstOrDefault();
            //Console.Write($"El producto mas caro:\n");
            //MostrarProductos(new List<Producto> {productoMasCaro});

            // 18. Obtener el producto más barato.
            //var productoMasBarato = productos.OrderBy(p => p.Precio).FirstOrDefault();
            //Console.Write($"El producto mas barato:\n");
            //MostrarProductos(new List<Producto> { productoMasBarato });

            // 19. Verificar si hay algún producto con precio mayor a 1000.
            //var productoMayor1000 = productos.Any(p => p.Precio > 1000);
            //Console.Write($"¿Existe producto con precio mayor a 1000?: {productoMayor1000}");

            // 20. Verificar si todos los productos tienen stock mayor a 5.
            //var productosStockMayor5 = productos.All(p => p.Stock > 5);
            //Console.Write($"¿Existe productos que tengan el stock mayor a 5?: {productosStockMayor5}");

            // 21. Contar cuántos productos hay en la categoría "Audio".
            //var audio = productos.Count(p => p.Categoria == "Audio");
            //Console.Write($"Cantidad de productos en la categoría Audio: {audio}");

            // 22. Agrupar los productos por categoría.
            //var productosCategorias = productos.GroupBy(p => p.Categoria).ToList();
            //Console.WriteLine("Productos organizados por categorías:\n");
            //foreach (var grupo in productosCategorias)
            //{
            //    Console.WriteLine($"Categoría: {grupo.Key}");
            //    MostrarProductos(grupo.ToList());
            //    Console.WriteLine();
            //}

            // 23. Obtener la categoría con más productos.
            //var categoriaMasProductos = productos.GroupBy(p => p.Categoria).OrderByDescending(g => g.Count()).FirstOrDefault();
            //Console.WriteLine($"La categoría con más productos es: {categoriaMasProductos.Key}");

            // 24. Obtener el stock total de todos los productos.
            //var stockTotal = productos.Sum(p => p.Stock);
            //Console.WriteLine($"El stock total de todos los productos: {stockTotal}");

            // 25. Obtener el producto con el nombre más largo.
            //var productoNombreMasLargo = productos.OrderByDescending(p => p.Nombre.Length).FirstOrDefault();
            //Console.WriteLine($"El producto con el nombre más largo es:\n");
            //MostrarProductos(new List<Producto> { productoNombreMasLargo });

            // 26. Obtener el producto con la descripción más corta.
            //var productoDescripcionMasCorta = productos.OrderBy(p => p.Descripcion.Length).FirstOrDefault();
            //Console.WriteLine($"El producto con la descripción más corta es:\n");
            //MostrarProductos(new List<Producto> { productoDescripcionMasCorta });

            // 27. Filtrar los productos cuya descripción contenga la palabra "pantalla".
            //var productosPantalla = productos.Where(p => p.Descripcion.Contains($"pantalla")).ToList();
            //Console.WriteLine($"Productos cuya descripción contiene la palabra 'pantalla':\n");
            //MostrarProductos(productosPantalla);

            // 28. Obtener el promedio de stock de los productos de la categoría "Almacenamiento".
            //var almacenamiento = productos.Where(p => p.Categoria == "Almacenamiento").Select(p => p.Stock).Average();
            //Console.WriteLine($"El promedio del stock de los productos de la categoría Almacenamiento: {almacenamiento}");

            // 29. Obtener los productos creados en una fecha específica (20/12/2022).
            //var fechaEspecifica = new DateTime(2022, 12, 20);
            //var productosFechaEspecifica = productos.Where(p => p.FechaCreacion.Date == fechaEspecifica.Date).ToList();
            //Console.WriteLine($"Productos creados el 20/12/2022:\n");
            //MostrarProductos(productosFechaEspecifica);

            // 30. Obtener los productos cuya ID sea par.
            //var productosIdPar = productos.Where(p => p.Id % 2 == 0).ToList();
            //Console.WriteLine($"Productos con ID par:\n");
            //MostrarProductos(productosIdPar);

            // 31. Obtener los productos cuya ID sea impar.
            //var productosIdImpar = productos.Where(p => p.Id % 2 != 0).ToList();
            //Console.WriteLine($"Productos con ID impar:\n");
            //MostrarProductos(productosIdImpar);

            // 32. Obtener los productos cuyo precio tenga un decimal mayor a .50.
            //var productosPrecioDecimalMayor50 = productos.Where(p => (p.Precio - Math.Floor(p.Precio)) > 0.50m).ToList();
            //Console.WriteLine($"Productos cuyo precio tiene un decimal mayor a .50:\n");
            //MostrarProductos(productosPrecioDecimalMayor50);

            // 33. Obtener los productos cuyo nombre tenga más de 10 caracteres.
            //var productosNombreMas10Caracteres = productos.Where(p => p.Nombre.Length > 10).ToList();
            //Console.WriteLine($"Productos cuyo nombre tiene más de 10 caracteres:\n");
            //MostrarProductos(productosNombreMas10Caracteres);

            // 34. Obtener los productos cuyo stock sea un número primo.
            //var productosStockPrimo = productos.Where(p => EsPrimo(p.Stock)).ToList();
            //Console.WriteLine($"Productos cuyo stock es un número primo:\n");
            //MostrarProductos(productosStockPrimo);

            // 35. Obtener los productos cuyo nombre contenga la palabra "Pro".
            //var productosNombrePro = productos.Where(p => p.Nombre.Contains("Pro")).ToList();
            //Console.WriteLine($"Productos cuyo nombre contiene la palabra 'Pro':\n");
            //MostrarProductos(productosNombrePro);

            // 36. Obtener los productos cuyo stock sea un múltiplo de 5.
            //var productosStockMultipo5 = productos.Where(p => p.Stock % 5 == 0).ToList();
            //Console.WriteLine($"Productos cuyo stock es un múltiplo de 5:\n");
            //MostrarProductos(productosStockMultipo5);

            // 37. Obtener los productos que tengan una descripción con más de 20 caracteres.
            //var productosDescripcionMas20Caracteres = productos.Where(p => p.Descripcion.Length > 20).ToList();
            //Console.WriteLine($"Productos con una descripción de más de 20 caracteres:\n");
            //MostrarProductos(productosDescripcionMas20Caracteres);

            // 38. Obtener los productos cuyo precio sea un número redondo (sin decimales).
            //var productosPrecioRedondo = productos.Where(p => p.Precio % 1 == 0).ToList();
            //Console.WriteLine($"Productos cuyo precio es un número redondo:\n");
            //MostrarProductos(productosPrecioRedondo);

            // 39. Obtener los productos que tengan exactamente dos palabras en su nombre.
            //var productos2MismasPalabrasNombre = productos.Where(p => p.Nombre.Split(' ').Length == 2).ToList();
            //Console.WriteLine($"Productos que tienen exactamente dos palabras en su nombre:\n");
            //MostrarProductos(productos2MismasPalabrasNombre);

            // 40. Obtener la cantidad de productos que no pertenecen a la categoría "General".
            var diferenteGeneral = productos.Count(p => p.Categoria != "General");
            Console.WriteLine($"Cantidad de productos que no pertenecen a la categoría General: {diferenteGeneral}");
        }

        static void MostrarProductos(List<Producto> productos)
        {
            foreach (var producto in productos)
            {
                Console.WriteLine($"ID: {producto.Id}, Nombre: {producto.Nombre}, Descripción: {producto.Descripcion}, Precio: {producto.Precio:C}, Stock: {producto.Stock}, Categoría: {producto.Categoria}, Fecha de Creación: {producto.FechaCreacion:d}");
            }
        }
        internal static bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return true;
            if (numero % 2 == 0) return false;
            for (int i = 3; i <= Math.Sqrt(numero); i += 2)
            {
                if (numero % i == 0) return false;
            }
            return true;
        }
    }
}