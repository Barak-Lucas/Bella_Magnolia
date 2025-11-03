using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class ProductoBE : Entidad
    {
        public string Codigo { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public CategoriaBE Categoria { get; set; }

        public decimal Precio { get; set; }

        public int Existencias { get; set; }

        public bool Activo { get; set; }



        public ProductoBE()
        {
            
        }

        public ProductoBE(string pCodigo, string pNombre, string pDesc, decimal pPrecio,  CategoriaBE pCat)
        {
            this.Codigo = pCodigo;
            this.Nombre = pNombre;
            this.Descripcion = pDesc;
            this.Categoria = pCat;
            this.Activo = true;
            this.Existencias = 0;
            this.Precio = pPrecio;
        }

        public ProductoBE(object[] pItemArray, CategoriaBE pCat)
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Codigo = Convert.ToString(pItemArray[1]);
            this.Nombre = Convert.ToString(pItemArray[2]);
            this.Categoria = pCat;
            this.Descripcion = Convert.ToString(pItemArray[4]);
            this.Existencias = Convert.ToInt32(pItemArray[5]);
            this.Activo = Convert.ToBoolean(pItemArray[6]);
            this.Precio = Convert.ToDecimal(pItemArray[7]);
        }

        public override string ToString()
        {
            return this.Nombre;
        }
    }
}
