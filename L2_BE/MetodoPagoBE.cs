using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class MetodoPagoBE : Entidad
    {
        public string Nombre { get; set; }

        public decimal Recargo { get; set; }

        public bool Activo { get; set; }

        public MetodoPagoBE()
        {
            
        }
        public MetodoPagoBE(string pNombre, decimal pDescuento)
        {
            this.Nombre = pNombre;
            this.Recargo = pDescuento;
            this.Activo = true;
        }

        public MetodoPagoBE(object[] pItemArray)
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Nombre = Convert.ToString(pItemArray[1]);
            this.Recargo = Convert.ToDecimal(pItemArray[2]);
            this.Activo = Convert.ToBoolean(pItemArray[3]);
        }

        public override string ToString()
        {
            if(this.Nombre == "NO APLICA")
            {
                return Nombre;
            }
            return $"{this.Nombre} + {this.Recargo}%";
        }
    }
}
