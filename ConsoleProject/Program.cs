using System;
using System.Collections.Generic;
using ConsoleProject.application;
using ConsoleProject.core;

namespace ConsoleProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Demostración de Casos de Uso de Artículos\n");

            // 1. Crear una instancia de ArticuloService
            ArticuloService articuloService = new ArticuloService();

            // 2. Agregar algunos artículos de ejemplo
            articuloService.AgregarArticulo(new Articulo { Nombre = "Camisa", Sku = "C001", Color = "Azul", Marca = "MarcaA", Precio = 25.50m, Stock = 15 });
            articuloService.AgregarArticulo(new Articulo { Nombre = "Pantalón", Sku = "P002", Color = "Negro", Marca = "MarcaB", Precio = 40.00m, Stock = 8 });
            articuloService.AgregarArticulo(new Articulo { Nombre = "Zapatos", Sku = "Z003", Color = "Marrón", Marca = "MarcaC", Precio = 60.75m, Stock = 3 });
            articuloService.AgregarArticulo(new Articulo { Nombre = "Gorra", Sku = "G004", Color = "Rojo", Marca = "MarcaA", Precio = 12.00m, Stock = 20 });
            articuloService.AgregarArticulo(new Articulo { Nombre = "Calcetines", Sku = "K005", Color = "Blanco", Marca = "MarcaB", Precio = 5.99m, Stock = 5 });

            // 3. Consultar y mostrar todos los artículos
            Console.WriteLine("--- Todos los Artículos ---");
            List<Articulo> todosLosArticulos = articuloService.ConsultarTodosArticulos();
            MostrarArticulos(todosLosArticulos);

            // 4. Consultar y mostrar artículos con existencia menor a 10
            Console.WriteLine("\n--- Artículos con Stock Menor a 10 ---");
            List<Articulo> articulosBajoStock = articuloService.ConsultarArticulosMenorA10();
            MostrarArticulos(articulosBajoStock);

            Console.WriteLine("\nDemostración finalizada.");
        }

        static void MostrarArticulos(List<Articulo> articulos)
        {
            if (articulos == null || articulos.Count == 0)
            {
                Console.WriteLine("No hay artículos para mostrar.");
                return;
            }

            foreach (var item in articulos)
            {
                Console.WriteLine($"Nombre: {item.Nombre}, SKU: {item.Sku}, Color: {item.Color}, Marca: {item.Marca}, Precio: {item.Precio:C}, Stock: {item.Stock}");
            }
        }
    }
}