using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class ComboBE : Entidad
    {
        public string Numero { get; set; }

        public string Nombre { get; set; }

        public bool Activo { get; set; }

        public List<ServicioBE> Servicios { get; set; }

        public ComboBE()
        {
            
        }

        public ComboBE(string pNombre,  List<ServicioBE> pServicios)
        {
            this.Nombre = pNombre;
            this.Servicios = pServicios;
        }

        public ComboBE(object[] pItemArray, List<ServicioBE> pServicios)
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Numero = Convert.ToString(pItemArray[1]);
            this.Nombre = Convert.ToString(pItemArray[2]);
            this.Activo = Convert.ToBoolean(pItemArray[3]);
            this.Servicios = pServicios;
        }


    }
}
