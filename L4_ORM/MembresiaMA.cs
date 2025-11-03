using L2_BE;
using L5_DAO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_ORM
{
    public static class MembresiaMA
    {
        static DAO dao = new DAO();

        static MembresiaMA()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pMembresia"></param>
        /// <returns>El ID de la membresía a través de dao.EjecutarScalar (SELECT SCOPE_IDENTITY();)</returns>
        public static int Alta(MembresiaBE pMembresia)
        {
            List<SqlParameter> parametros = new List<SqlParameter> 
            {
                new SqlParameter("@Numero", pMembresia.Numero),
                new SqlParameter("@ClienteID", pMembresia.Cliente.ID),
                new SqlParameter("@Vencimiento", pMembresia.Vencimiento),
            };

            string nonQuery = "INSERT INTO MembresiaVIP (Numero, ClienteID, Vencimiento) " +
                              "VALUES (@Numero, @ClienteID, @Vencimiento) " +
                              "SELECT SCOPE_IDENTITY();";

            return Convert.ToInt32(dao.EjecutarScalar(nonQuery, parametros));
        }

        public static List<MembresiaBE> ConsultarMembresias()
        {
            List<MembresiaBE> listaReturn = new List<MembresiaBE>();
            List<ClienteBE> clientes = ClienteMA.ConsultarClientes();

            string query = "SELECT * FROM MembresiaVIP";

            foreach (object[] membresia in dao.EjecutarQuery(query))
            {
                ClienteBE cliente = clientes.Find(x => x.ID == Convert.ToInt32(membresia[2]));
                listaReturn.Add(new MembresiaBE(membresia, cliente));
            }

            return listaReturn;
        }

        public static decimal ConsultarValor()
        {
            string query = "SELECT Precio FROM PrecioMembresiaVIP";

            object[] precio = dao.EjecutarQuery(query).FirstOrDefault();
            decimal pPrecio = Convert.ToDecimal(precio[0]);

            return pPrecio;
        }

        public static void ModificarPrecio(decimal pPrecio)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Precio", pPrecio),
            };

            string nonQuery = "UPDATE PrecioMembresiaVIP " +
                              "SET Precio = @Precio ";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void Renovar(MembresiaBE pMembresia)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID", pMembresia.ID),
                new SqlParameter("@NuevoVencimiento", pMembresia.Vencimiento),
            };

            string nonQuery = "UPDATE MembresiaVIP " +
                              "SET Vencimiento = @NuevoVencimiento " +
                              "WHERE ID = @ID ";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void Finalizar(MembresiaBE pMembresia)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ClienteID", pMembresia.Cliente.ID),
                new SqlParameter("@Vencimiento", pMembresia.Vencimiento),
            };

            string nonQuery = "UPDATE MembresiaVIP SET Vencimiento = @Vencimiento WHERE ClienteID = @ClienteID; " ;
            dao.EjecutarNonQuery(nonQuery, parametros);
        }
    }
}
