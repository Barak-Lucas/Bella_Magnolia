using L2_BE;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L5_DAO;

namespace L4_ORM
{
    public static class FacturaMA
    {
        static DAO dao = new DAO();

        static FacturaMA()
        {

        }
        public static void Alta(FacturaBE pFactura)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ClienteID", pFactura.Cliente.ID),
                new SqlParameter($"@DescuentoID", pFactura.DescuentoAplicado.ID),
                new SqlParameter($"@MetodoPagoID", pFactura.MetodoPago.ID),
                new SqlParameter($"@Numero", pFactura.Numero),
                new SqlParameter($"@Fecha", pFactura.Fecha),
                new SqlParameter($"@Concepto", pFactura.Concepto),
                new SqlParameter($"@Subtotal", pFactura.SubTotal),
                new SqlParameter($"@Total", pFactura.Total),
                
            };

            string query = "";
            
            if(pFactura.Seña.ID != 0)
            {
                parametros.Add(new SqlParameter($"@FacturaSeñaID", pFactura.Seña.ID));

                query = $"INSERT INTO FACTURA (ClienteID, DescuentoID, MetodoPagoID, Numero, FechaHora, Concepto, Subtotal, Total) " +
                          $"VALUES (@ClienteID, @DescuentoID, @MetodoPagoID, @Numero, @Fecha, @Concepto, @Subtotal, @Total ) ";

            }
            else
            {
                 query = $"INSERT INTO FACTURA (ClienteID, DescuentoID, MetodoPagoID, Numero, FechaHora, Concepto, Subtotal, Total) " +
                          $"VALUES (@ClienteID, @DescuentoID, @MetodoPagoID, @Numero, @Fecha, @Concepto, @Subtotal, @Total ) ";
            }

                dao.EjecutarNonQuery(query, parametros);

        }

        public static void Alta(FacturaSeñaBE pFactura)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ClienteID", pFactura.Cliente.ID),                
                new SqlParameter($"@Numero", pFactura.Numero),
                new SqlParameter($"@FechaHora", pFactura.Fecha),
                new SqlParameter($"@Estado", pFactura.Estado),
                new SqlParameter($"@Concepto", pFactura.Concepto),
                new SqlParameter($"@Total", pFactura.Total)
            };

            string query = $"INSERT INTO FacturaSeña (ClienteID,  Numero, FechaHora, Concepto, Total, Estado) " +
                           $"VALUES (@ClienteID,  @Numero, @FechaHora, @Concepto,  @Total, @Estado) " +
                           $"";

            dao.EjecutarNonQuery(query, parametros);

        }
        public static void Alta(FacturaMembresiaBE pFactura)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@Numero", pFactura.Numero),
                new SqlParameter($"@ClienteID", pFactura.Cliente.ID),
                new SqlParameter($"@MembresiaID", pFactura.Membresia.ID),
                new SqlParameter($"@FechaHora", pFactura.Fecha),
                new SqlParameter($"@Concepto", pFactura.Concepto),
                new SqlParameter($"@Total", pFactura.Total),
                new SqlParameter($"@DescuentoID", pFactura.DescuentoAplicado.ID),
                new SqlParameter($"@MetodoPagoID", pFactura.MetodoPago.ID),
                new SqlParameter($"@SubTotal", pFactura.SubTotal)
            };

            string query = $"INSERT INTO FacturaMembresia (Numero, MembresiaID, ClienteID, FechaHora, Concepto, Total, MetodoPagoID, DescuentoID, Subtotal) " +
                           $"VALUES (@Numero, @MembresiaID, @ClienteID, @FechaHora, @Concepto,  @Total, @MetodoPagoID, @DescuentoID, @Subtotal) " +
                           $"";

            dao.EjecutarNonQuery(query, parametros);

        }

        public static void Alta(FacturaVentaBE pFactura)
        {
            if (pFactura.Cliente == null) throw new Exception("Por el momento, sistema no admite ventas sin cliente registrado. ");
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@Numero", pFactura.Numero),
                new SqlParameter($"@EmpleadaID", pFactura.Vendedor.ID),
                new SqlParameter($"@ClienteID", pFactura.Cliente.ID),
                new SqlParameter($"@FechaHora", pFactura.Fecha),
                new SqlParameter($"@Concepto", pFactura.Concepto),
                new SqlParameter($"@Total", pFactura.Total),
                new SqlParameter($"@DescuentoID", pFactura.DescuentoAplicado.ID),
                new SqlParameter($"@MetodoPagoID", pFactura.MetodoPago.ID),
                new SqlParameter($"@SubTotal", pFactura.SubTotal)
            };

            string query = $"INSERT INTO FacturaVenta (Numero, EmpleadaID, ClienteID, FechaHora, Concepto, Total, MetodoPagoID, DescuentoID, Subtotal) " +
                           $"VALUES (@Numero, @EmpleadaID, @ClienteID, @FechaHora, @Concepto,  @Total, @MetodoPagoID, @DescuentoID, @Subtotal) " +
                           $"";

            dao.EjecutarNonQuery(query, parametros);

        }

        public static List<FacturaBE> ConsultarFacturas()
        {
            List<FacturaBE> listaReturn = new List<FacturaBE>();
            string query = "SELECT * FROM Factura";

            foreach (object[] factura in dao.EjecutarQuery(query))
            {


                ClienteBE cliente = ClienteMA.ConsultarClientes().Find(c => c.ID == Convert.ToInt32(factura[1]));
                DescuentoBE descuento = DescuentoMA.BuscarDescuento(Convert.ToInt32(factura[2]));
                MetodoPagoBE metodo = MetodoPagoMA.BuscarMetodoPago(Convert.ToInt32(factura[3]));
                FacturaSeñaBE seña = BuscarSeñaFactura(factura[9], cliente);
                //Lo que pasa acá es que nunca uso los servicios de la factura. Eliminé la tabla ServiciosFactura porque nunca la usé, literal. 
                //El listado de los servicios cobrados que da en el concepto de la factura, así que... veamos qué onda
                listaReturn.Add(new FacturaBE(factura, metodo, cliente, new List<ServicioBE>(), descuento, seña));
              
            }

            return listaReturn;
        }

        public static List<FacturaSeñaBE> ConsultarFacturasSeñas()
        {
            List<FacturaSeñaBE> listaReturn = new List<FacturaSeñaBE>();

            string query = "SELECT * FROM FacturaSeña";

            foreach (object[] factura in dao.EjecutarQuery(query))
            {
                ClienteBE cliente = ClienteMA.ConsultarClientes().Find(c => c.ID == Convert.ToInt32(factura[6]));
                listaReturn.Add(new FacturaSeñaBE(factura, cliente));
            }

            return listaReturn;
        }

        public static List<ServicioBE> ConsultarServiciosFactura(int pFacturaID)
        {
            List<ServicioBE> listaReturn = new List<ServicioBE>();
            List<SqlParameter> parametros = new List<SqlParameter>
            {
               new SqlParameter($"@facturaID", pFacturaID)
            };

            string query = $"SELECT s.ID, s.NumeroServicio, s.Nombre, s.Descripcion, s.Precio, s.Activo " +
                           $"FROM Servicio s " +
                           $"INNER JOIN ServicioFactura sf " +
                           $"on s.ID = sf.ServicioID " +
                           $"WHERE sf.FacturaID = @facturaID";

            foreach (object[] servicio in dao.EjecutarQuery(query, parametros))
            {
                listaReturn.Add(new ServicioBE(servicio));
            }

            return listaReturn;
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pSeñaID"></param>
        /// <param name="pCliente"></param>
        /// <returns>La seña según el ID proporcionado con su cliente o una seña vacía si no encuentra ninguna</returns>
        public static FacturaSeñaBE BuscarSeñaFactura(object pSeñaID, ClienteBE pCliente)
        {
            if(pSeñaID is not DBNull)
            {
                List<SqlParameter> parametro = new List<SqlParameter> 
                {
                    new SqlParameter($"@ID", pSeñaID) 
                };

                string query = $"Select * from FacturaSeña where ID = @ID";

                object[]? retorno = dao.EjecutarQuery(query, parametro).FirstOrDefault();

                return retorno != null ? new FacturaSeñaBE(retorno, pCliente) : new FacturaSeñaBE();

            }

            return new FacturaSeñaBE();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pCliente"></param>
        /// <returns>Retorna las señas del cliente o una seña vacía si no encuentra ninguna</returns>
        public static List<FacturaSeñaBE> BuscarSeñasCliente(ClienteBE pCliente)
        {
            List<FacturaSeñaBE> listaReturn = new List<FacturaSeñaBE>();

            List<SqlParameter> parametro = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pCliente.ID)
            };

            string query = $"Select * from FacturaSeña where ClienteID = @ID";

            foreach(object[] seña in dao.EjecutarQuery(query, parametro))
            {
                listaReturn.Add(new FacturaSeñaBE(seña, pCliente));
            }

            return listaReturn;

        }

        public static void ConsumirSeña(FacturaSeñaBE pFactura)
        {

            List<SqlParameter> parametro = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pFactura.ID)
            };

            string query = $"UPDATE FacturaSeña SET Estado = 'Aplicada' where ID = @ID";

            dao.EjecutarNonQuery(query, parametro);
        }

        public static List<FacturaMembresiaBE> ConsultarFacturasMembresias()
        {
            List<FacturaMembresiaBE> listaReturn = new List<FacturaMembresiaBE>();


            string query = $"SELECT * FROM FacturaMembresia";

            foreach (object[] facturaMemb in dao.EjecutarQuery(query))
            {
                ClienteBE cliente = ClienteMA.ConsultarClientes().Find(x => x.ID == Convert.ToInt32(facturaMemb[3]));
                MembresiaBE membresia = MembresiaMA.ConsultarMembresias().Find(x => x.ID == Convert.ToInt32(facturaMemb[2]));
                MetodoPagoBE metodo = MetodoPagoMA.BuscarMetodoPago(Convert.ToInt32(facturaMemb[7]));
                DescuentoBE descuento = DescuentoMA.BuscarDescuento(Convert.ToInt32(facturaMemb[8]));

                listaReturn.Add(new FacturaMembresiaBE(facturaMemb, membresia, cliente, metodo, descuento));
            }

            return listaReturn;
        }
    }
}
