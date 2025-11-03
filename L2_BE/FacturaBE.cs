using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace L2_BE
{
    public class FacturaBE : Entidad
    {
        public string Numero { get; set; }

        public virtual ClienteBE Cliente { get; set; }

        public virtual DateTime Fecha { get; set; }


        //Antes de aplicar descuentos o impuestos
        public virtual decimal SubTotal { get; set; }
        public FacturaSeñaBE Seña { get; set; } = new FacturaSeñaBE() {Total = 0};
        public virtual decimal Total { get; set; }

        public virtual string Concepto { get; private set; }


        public virtual MetodoPagoBE MetodoPago { get; set; }

        public virtual List<ServicioBE> ServiciosCobrados { get; set; }

        public virtual DescuentoBE DescuentoAplicado { get; set; }




        public FacturaBE()
        {

        }

        public FacturaBE(ClienteBE pCliente, List<ServicioBE> pServicios, MetodoPagoBE pMetodo, DescuentoBE pDescuento, string pConcepto, decimal pSubTotal, decimal pTotal, FacturaSeñaBE pSeña = null) : this()
        {
            this.Cliente = pCliente;
            this.ServiciosCobrados = pServicios;
            this.MetodoPago = pMetodo;
            this.DescuentoAplicado = pDescuento;
            this.Fecha = DateTime.Now;
            this.SubTotal = pSubTotal;
            this.Total = pTotal;
            this.Concepto = pConcepto;
            this.Seña = pSeña;
        }

        public FacturaBE(object[] pItemArray, MetodoPagoBE pMetodo, ClienteBE pCliente, List<ServicioBE> pServicios, DescuentoBE pDescuento, FacturaSeñaBE pSeña = null)
        {
            this.ID = (int)pItemArray[0];
            this.Cliente = pCliente;
            this.DescuentoAplicado = pDescuento;
            this.MetodoPago = pMetodo;
            this.ServiciosCobrados = pServicios;
            this.Numero = Convert.ToString(pItemArray[4]);
            this.Fecha = Convert.ToDateTime(pItemArray[5]);
            this.Concepto = Convert.ToString(pItemArray[6]);
            this.SubTotal = Convert.ToDecimal(pItemArray[7]);
            this.Total = Convert.ToDecimal(pItemArray[8]);
            this.Seña = pSeña;
        }
    }

    public class FacturaSeñaBE : Entidad
    {
        public string Numero { get; set; }

        public  ClienteBE Cliente { get; set; }

        public  DateTime Fecha { get; set; }

        public  string Concepto { get; set; }

        public  decimal Total { get; set; }

        public EstadoSeña Estado { get; set; }

        public enum EstadoSeña
        {
            Pendiente,
            Aplicada
        }

        public FacturaSeñaBE()
        {
            
        }

        public FacturaSeñaBE(ClienteBE pCliente, string pConcepto, decimal pTotal)
        {
            this.Cliente = pCliente;
            this.Fecha = DateTime.Now;
            this.Total = pTotal;
            this.Concepto = pConcepto;
            this.Estado = EstadoSeña.Pendiente;
        }

        public FacturaSeñaBE(object[] pItemArray, ClienteBE pCliente)
        {
            this.ID = (int)pItemArray[0];
            this.Cliente = pCliente;
            this.Numero = Convert.ToString(pItemArray[1]);
            this.Fecha = Convert.ToDateTime(pItemArray[2]);
            this.Total = Convert.ToDecimal(pItemArray[3]);
            this.Concepto = Convert.ToString(pItemArray[4]);
            this.Estado = Enum.Parse<EstadoSeña>(Convert.ToString(pItemArray[5]));
        }

        public override string ToString()
        {
            return Total.ToString("C2");
        }
    }

    public class FacturaMembresiaBE : Entidad
    {
        public string Numero { get; set; }
        public MembresiaBE Membresia { get; set; }

        public ClienteBE Cliente { get; set; }

        public DateTime Fecha { get; set; }

        public string Concepto { get; set; }

        public decimal Total { get; set; }

        public decimal SubTotal { get; set; }

        public virtual MetodoPagoBE MetodoPago { get; set; }

        public virtual DescuentoBE DescuentoAplicado { get; set; }

        public FacturaMembresiaBE()
        {

        }

        public FacturaMembresiaBE(MembresiaBE pMembresia, ClienteBE pCliente, MetodoPagoBE pMetodo, DescuentoBE pDesc, string pConcepto, decimal subTotal, decimal pTotal)
        {
            this.Membresia = pMembresia;
            this.Cliente = pCliente;
            this.Fecha = DateTime.Now;
            this.SubTotal = subTotal;
            this.Total = pTotal;
            this.Concepto = pConcepto;
            this.MetodoPago = pMetodo;
            this.DescuentoAplicado = pDesc;

        }

        public FacturaMembresiaBE(object[] pItemArray, MembresiaBE pMembresia, ClienteBE pCliente, MetodoPagoBE pMetodo, DescuentoBE pDesc)
        {
            this.ID = (int)pItemArray[0];
            this.Numero = Convert.ToString(pItemArray[1]);
            this.Membresia = pMembresia;
            this.Cliente = pCliente;
            this.MetodoPago = pMetodo;
            this.DescuentoAplicado = pDesc;
            this.Fecha = Convert.ToDateTime(pItemArray[4]);
            this.Concepto = Convert.ToString(pItemArray[5]);
            this.Total = Convert.ToDecimal(pItemArray[6]);
            this.SubTotal = Convert.ToDecimal(pItemArray[9]);

        }

        public override string ToString()
        {
            return Total.ToString("C2");
        }
    }

    public class FacturaVentaBE : Entidad
    {
        public string Numero { get; set; }

        public List<ItemCarritoBE> Carrito { get; set; }

        public ClienteBE Cliente { get; set; }

        public DateTime Fecha { get; set; }

        public string Concepto { get; set; }

        public decimal Total { get; set; }

        public decimal SubTotal { get; set; }

        public virtual MetodoPagoBE MetodoPago { get; set; }

        public virtual DescuentoBE DescuentoAplicado { get; set; }

        public UsuarioBE Vendedor { get; set; }

        public FacturaVentaBE()
        {

        }

        public FacturaVentaBE(List<ItemCarritoBE> pCarrito, ClienteBE pCliente, MetodoPagoBE pMetodo, DescuentoBE pDesc, UsuarioBE pUser,  string pConcepto, decimal subTotal, decimal pTotal)
        {
            this.Carrito = pCarrito;
            this.Cliente = pCliente;
            this.Fecha = DateTime.Now;
            this.SubTotal = subTotal;
            this.Total = pTotal;
            this.Concepto = pConcepto;
            this.MetodoPago = pMetodo;
            this.DescuentoAplicado = pDesc;
            this.Vendedor = pUser;
        }

        public FacturaVentaBE(object[] pItemArray, ClienteBE pCliente, MetodoPagoBE pMetodo, DescuentoBE pDesc, UsuarioBE pUser)
        {
            this.ID = (int)pItemArray[0];
            this.Numero = Convert.ToString(pItemArray[1]);
            this.Cliente = pCliente;
            this.MetodoPago = pMetodo;
            this.DescuentoAplicado = pDesc;
            this.Fecha = Convert.ToDateTime(pItemArray[4]);
            this.Concepto = Convert.ToString(pItemArray[5]);
            this.Total = Convert.ToDecimal(pItemArray[6]);
            this.SubTotal = Convert.ToDecimal(pItemArray[9]);
            this.Vendedor = pUser;
        }

        public override string ToString()
        {
            return Total.ToString("C2");
        }
    }
}
