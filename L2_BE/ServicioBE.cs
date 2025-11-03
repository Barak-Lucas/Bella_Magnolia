using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class ServicioBE : Entidad
    {
        public string Numero { get; set; }
        public  string Nombre { get; set; }

        public  string Descripcion { get; set; }

        public decimal Precio { get; set; }

        public bool Activo { get; set; }

        public bool Consumido { get; set; }

        public ServicioBE()
        {
            
        }

        public ServicioBE(string pNombre, decimal pPrecio, string pDescripcion = "")
        {
            this.Nombre = pNombre;
            this.Descripcion = pDescripcion == "" ? pNombre : pDescripcion;
            this.Precio = pPrecio;
            this.Activo = true;
        }

        public ServicioBE(string pCodigo, string pNombre, decimal pPrecio, string pDescripcion = "")
        {
            this.Numero = pCodigo;
            this.Nombre = pNombre;
            this.Descripcion = pDescripcion == "" ? pNombre : pDescripcion;
            this.Precio = pPrecio;
            this.Activo = true;
        }

        public ServicioBE(object[] pItemArray) 
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Numero = Convert.ToString(pItemArray[1]);
            this.Nombre = pItemArray[2].ToString();
            this.Descripcion = pItemArray[3].ToString();
            this.Precio = Convert.ToDecimal(pItemArray[4]);
            this.Activo = Convert.ToBoolean(pItemArray[5]);

            //Esto es para la consulta de Servicios del Combo. Solo esa consulta trae un array de 7 posiciones. 
            if(pItemArray.Count() > 6)
            {
                this.Consumido = Convert.ToBoolean(pItemArray[6]);
            }
        }

        public override string ToString()
        {
            return $"{this.Nombre}";
        }
    }
}
