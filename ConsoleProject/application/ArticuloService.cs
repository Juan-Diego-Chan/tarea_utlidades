using System.Collections.Generic;
using System.Linq;
using ConsoleProject.core;

namespace ConsoleProject.application
{
    public class ArticuloService
    {
        private List<Articulo> _articulos;

        public ArticuloService()
        {
            _articulos = new List<Articulo>();
        }

        public List<Articulo> ConsultarTodosArticulos()
        {
            return _articulos;
        }

        public List<Articulo> ConsultarArticulosMenorA10()
        {
            return _articulos.Where(a => a.Stock < 10).ToList();
        }

        public void AgregarArticulo(Articulo articulo)
        {
            _articulos.Add(articulo);
        }
    }
}
