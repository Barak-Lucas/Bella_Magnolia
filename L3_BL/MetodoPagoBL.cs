using L2_BE;
using L4_ORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_BL
{
    public class MetodoPagoBL
    {

        public MetodoPagoBL()
        {

        }

        public void Alta(MetodoPagoBE pMetodo)
        {
            MetodoPagoMA.Alta(pMetodo);
        }

        public void Baja(MetodoPagoBE pMetodo)
        {
            MetodoPagoMA.Baja(pMetodo);
        }

        public void Modificar(MetodoPagoBE pMetodo)
        {
            MetodoPagoMA.Modificar(pMetodo);
        }

        public List<MetodoPagoBE> ConsultarMetodosPago()
        {
            return MetodoPagoMA.ConsultarMetodosPago().Where(m => m.Activo).ToList();
        }
    }
}
