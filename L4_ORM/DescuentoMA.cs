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
    public class DescuentoMA
    {
        static DAO dao = new DAO();
        public DescuentoMA()
        {

        }

        public static void Alta(DescuentoBE pDto)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@nombre", pDto.Nombre),
                new SqlParameter($"@porcentaje", pDto.Porcentaje),
                new SqlParameter($"@activo", true)
            };

            string query = $"INSERT INTO Descuento (Nombre, Porcentaje, Activo) " +
                           $"VALUES (@Nombre, @Porcentaje, @Activo)";

            dao.EjecutarNonQuery(query, parametros);
        }

        public static void Baja(DescuentoBE pDto)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pDto.ID),
                new SqlParameter($"Activo", false)
            };

            string query = $"UPDATE Descuento " +
                           $"SET Activo = @Activo " +
                           $"WHERE ID = @ID";

            dao.EjecutarNonQuery(query, parametros);
        }

        

        public static void Modificar(DescuentoBE pDto)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pDto.ID),
                new SqlParameter($"@Porcentaje", pDto.Porcentaje),
                new SqlParameter($"@Activo", pDto.Activo),
                new SqlParameter($"@Nombre", pDto.Nombre)

            };

            string query = $"UPDATE Descuento " +
                           $"SET " +
                           $"Porcentaje = @Porcentaje, " +
                           $"Nombre = @Nombre, " +
                           $"Activo = @Activo " +
                           $"WHERE ID = @ID";

            dao.EjecutarNonQuery(query, parametros);
        }

        public static List<DescuentoBE> ConsultarDescuentos()
        {
            string query = $"SELECT * FROM Descuento";

            List<DescuentoBE> listaReturn = new List<DescuentoBE>();

            foreach (object[] deto in dao.EjecutarQuery(query))
            {
                listaReturn.Add(new DescuentoBE(deto));
            }

            return listaReturn;
        }

        public static DescuentoBE? BuscarDescuento(int pID)
        {
            return ConsultarDescuentos().Find(d => d.ID == pID);
        }
    }
}
