using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class CategoriaBE : Entidad
    {
        public string Nombre { get; set; }

        public bool Activa { get; set; }

        public CategoriaBE()
        {
            
        }

        public CategoriaBE(string pNombre)
        {
            this.Nombre = pNombre;
            this.Activa = true;
        }

        public CategoriaBE(object[] pItemArray)
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Nombre = Convert.ToString(pItemArray[1]);
            this.Activa = Convert.ToBoolean(pItemArray[2]);
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
