using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class DescuentoBE : Entidad
    {
        public string Nombre { get; set; }

        public int Porcentaje { get; set; }

        public bool Activo { get; set; }

        public DescuentoBE()
        {
            
        }
        public DescuentoBE(string pNombre, int pDescuento)
        {
            this.Nombre = pNombre;
            this.Porcentaje = pDescuento;
            this.Activo = true;
        }

        public DescuentoBE(object[] pItemArray)
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Nombre = Convert.ToString(pItemArray[1]);
            this.Porcentaje = Convert.ToInt32(pItemArray[2]);
            this.Activo = Convert.ToBoolean(pItemArray[3]);
        }

        public override string ToString()
        {
            if (this.Nombre == "NO APLICA")
            {
                return Nombre;
            }
            return $"{this.Nombre} - {this.Porcentaje}%";
        }

    }
}
