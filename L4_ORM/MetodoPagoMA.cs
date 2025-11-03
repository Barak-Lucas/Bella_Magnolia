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
    public class MetodoPagoMA
    {
        static DAO dao = new DAO();

        public MetodoPagoMA()
        {

        }
        public static void Alta(MetodoPagoBE pMetodo)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@nombre", pMetodo.Nombre),
                new SqlParameter($"@recargo", pMetodo.Recargo),
                new SqlParameter($"@activo", true)
            };

            string query = $"INSERT INTO MetodoPago (Nombre, Recargo, Activo) " +
                           $"VALUES (@Nombre, @Recargo, @Activo)";

            dao.EjecutarNonQuery(query, parametros);
        }

        public static void Baja(MetodoPagoBE pMetodo)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pMetodo.ID),
                new SqlParameter($"Activo", false)
            };

            string query = $"UPDATE MetodoPago " +
                           $"SET Activo = @Activo " +
                           $"WHERE ID = @ID";

            dao.EjecutarNonQuery(query, parametros);
        }



        public static void Modificar(MetodoPagoBE pMetodo)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pMetodo.ID),
                new SqlParameter($"@Recargo", pMetodo.Recargo),
                new SqlParameter($"@Activo", pMetodo.Activo),
                new SqlParameter($"@Nombre", pMetodo.Nombre)

            };

            string query = $"UPDATE MetodoPago " +
                           $"SET " +
                           $"Recargo = @Recargo, " +
                           $"Nombre = @Nombre, " +
                           $"Activo = @Activo " +
                           $"WHERE ID = @ID";

            dao.EjecutarNonQuery(query, parametros);
        }

        public static List<MetodoPagoBE> ConsultarMetodosPago()
        {
            string query = $"SELECT * FROM MetodoPago";

            List<MetodoPagoBE> listaReturn = new List<MetodoPagoBE>();

            foreach (object[] metodo in dao.EjecutarQuery(query))
            {
                listaReturn.Add(new MetodoPagoBE(metodo));
            }

            return listaReturn;
        }

        public static MetodoPagoBE? BuscarMetodoPago(int pID)
        {
            return ConsultarMetodosPago().Find(m => m.ID == pID);
        }
    }
}
