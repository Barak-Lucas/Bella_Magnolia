using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L2_BE;
using L4_ORM;

namespace L3_BL
{
    public class DescuentoBL
    {

        public DescuentoBL()
        {
        }

        public void Alta(DescuentoBE pDto)
        {
            DescuentoMA.Alta(pDto);
        }

        public void Baja(DescuentoBE pDto)
        {
            DescuentoMA.Baja(pDto);
        }

        public void Modificar(DescuentoBE pDto)
        {
            DescuentoMA.Modificar(pDto);
        }
        
        public List<DescuentoBE> ConsultarDescuentos()
        {
            return DescuentoMA.ConsultarDescuentos();
        }

    }
}
