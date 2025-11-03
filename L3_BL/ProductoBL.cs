using L2_BE;
using L4_ORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_BL
{
    public class ProductoBL
    {
        
        public ProductoBL()
        {
            
        }

        public void AltaProducto(ProductoBE pProducto)
        {
            ProductoMA.AltaProducto(pProducto);
        }

        public void BajaProducto(ProductoBE pProducto)
        {
            ProductoMA.BajaProducto(pProducto);
        }

        public void ModificarProducto(ProductoBE pProducto)
        {
            ProductoMA.ModificarProducto(pProducto);
        }

        public void IncrementarExistencias(ProductoBE pProducto, int pAdicion )
        {
            ProductoMA.ModificarExistencias(pProducto,  pAdicion);
        }
        public void DecrementarExistencias(ProductoBE pProducto, int pResta)
        {
            pProducto.Existencias -= pResta;
            ProductoMA.ModificarExistencias(pProducto, pResta);
        }

        public List<ProductoBE> ConsultarProductos()
        {
            return ProductoMA.ConsultarProductos().Where(x => x.Activo).ToList();
        }

        public void AltaCategoria(CategoriaBE pCat)
        {
            ProductoMA.AltaCategoria(pCat);
        }

        public void BajaCategoria(CategoriaBE pCat)
        {
            ProductoMA.BajaCategoria(pCat);
        }

        public void ModificarCategoria(CategoriaBE pCat)
        {
            ProductoMA.ModificarCategoria(pCat);
        }

        public List<CategoriaBE> ConsultarCategorias()
        {
            return ProductoMA.ConsultarCategorias().Where(x => x.Activa).ToList();
        }
    }
}
