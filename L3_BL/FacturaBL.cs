using L2_BE;
using L4_ORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GeneradoresDeNumero.GeneradoresDeNumero;

namespace L3_BL
{
    public class FacturaBL
    {

        public FacturaBL()
        {
        }

        public void Alta(FacturaBE pFactura)
        {
            pFactura.Numero = GenerarNumeroFactura();
            FacturaMA.Alta(pFactura);
        }

        public void Alta(FacturaSeñaBE pFactura)
        {
            pFactura.Numero = GenerarNumeroFactura();
            FacturaMA.Alta(pFactura);
        }

        public void Alta(FacturaMembresiaBE pFactura)
        {
            pFactura.Numero = GenerarNumeroFactura();
            FacturaMA.Alta(pFactura);
        }

        public void Alta(FacturaVentaBE pFactura)
        {
            pFactura.Numero = GenerarNumeroFactura();
            FacturaMA.Alta(pFactura);
        }

        public void ConsumirSeña(FacturaSeñaBE pFactura)
        {
            FacturaMA.ConsumirSeña(pFactura);
        }

        public List<FacturaBE> ConsultarFacturas() 
        {
            return FacturaMA.ConsultarFacturas();
        }

        public List<FacturaSeñaBE> BuscarSeñaCliente(ClienteBE pCliente)
        {
            return FacturaMA.BuscarSeñasCliente(pCliente);
        }

        public List<FacturaSeñaBE> ConsultarFacturasSeñas()
        {
            return FacturaMA.ConsultarFacturasSeñas();
        }

        public List<FacturaMembresiaBE> ConsultarFacturasMembresias()
        {
            return FacturaMA.ConsultarFacturasMembresias();
        }

    }
}
