using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class ItemCarritoBE
    {
        public ProductoBE Producto { get; set; }

        public string Codigo => this.Producto.Codigo;

        public int Cantidad { get; set; }

        public decimal Precio => this.Producto.Precio * this.Cantidad;

        public decimal PrecioUnitario => this.Producto.Precio;


        public ItemCarritoBE(ProductoBE pProducto, int pCant)
        {
            this.Producto = pProducto;
            this.Cantidad = pCant;
        }

    }
}
