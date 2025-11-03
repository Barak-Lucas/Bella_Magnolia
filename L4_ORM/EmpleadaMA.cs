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
    public class EmpleadaMA
    {
        static DAO dao = new DAO();
        static EmpleadaMA()
        {

        }
        public static void AltaEmpleada(EmpleadaBE pEmpleada)
        { 
            List<SqlParameter> parametros = new List<SqlParameter> 
            {
                new SqlParameter($"@Numero", pEmpleada.Numero),
                new SqlParameter($"@Nombre", pEmpleada.Nombre),
                new SqlParameter($"@Apellido", pEmpleada.Apellido),
                new SqlParameter($"@DNI", pEmpleada.DNI),
                new SqlParameter($"@WhatsApp", pEmpleada.WhatsApp),
                new SqlParameter($"@Nacimiento", pEmpleada.Nacimiento),
                new SqlParameter($"@Activa", pEmpleada.Activo),
            };

            string nonQuery = $"INSERT INTO Empleada (NUMERO, NOMBRE, APELLIDO, DNI, WhatsApp, NACIMIENTO, ACTIVA) " +
                              $"VALUES (@Numero, @Nombre, @Apellido, @DNI, @WhatsApp, @Nacimiento, @Activa) ";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static int ModificarEmpleada(EmpleadaBE pEmpleada)
        {

            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pEmpleada.ID),
                new SqlParameter($"@Nombre", pEmpleada.Nombre),
                new SqlParameter($"@Apellido", pEmpleada.Apellido),
                new SqlParameter($"@DNI", pEmpleada.DNI),
                new SqlParameter($"@WhatsApp", pEmpleada.WhatsApp),
                new SqlParameter($"@Nacimiento", pEmpleada.Nacimiento),
                new SqlParameter($"@Activa", pEmpleada.Activo),
            };

            string pNonQuery = "UPDATE Empleada " +
                                "SET " +
                                $"Nombre = @Nombre, " +
                                $"Apellido = @Apellido, " +
                                $"DNI = @DNI, " +
                                $"WhatsApp = @WhatsApp, " +
                                $"Nacimiento = @Nacimiento, " +
                                $"Activa = @Activa " +
                                $"WHERE ID = @ID "; 

            return dao.EjecutarNonQuery(pNonQuery, parametros);
        }

        public static List<EmpleadaBE> ConsultarEmpleadas()
        {
            string query = $"Select * from Empleada";
            List<EmpleadaBE> listaReturn = new List<EmpleadaBE>();

            foreach (object[] array in dao.EjecutarQuery(query))
            {
                listaReturn.Add(new EmpleadaBE(array));
            }

            return listaReturn;
        }

        public static EmpleadaBE? BuscarEmpleada(int pEmpleadaID)
        {
            string query = $"Select * FROM Empleada WHERE ID = {pEmpleadaID}";
            EmpleadaBE empleadaReturn = new EmpleadaBE();

            if (dao.EjecutarQuery(query).Count > 0)
            {
                object[] respuesta = dao.EjecutarQuery(query).First();

                empleadaReturn = new EmpleadaBE(respuesta);
            }

            return empleadaReturn;
        }

        public static EmpleadaBE? BuscarEmpleada(string pNumeroEmpleada)
        {
            string query = $"Select * FROM Empleada WHERE Numero = '{pNumeroEmpleada}'";
            EmpleadaBE empleadaReturn = new EmpleadaBE();

            if (dao.EjecutarQuery(query).Count > 0)
            {
                object[] respuesta = dao.EjecutarQuery(query).First();

                empleadaReturn = new EmpleadaBE(respuesta);
            }

            return empleadaReturn;
        }

        public static bool BajaEmpleada(int pEmpleadaID)
        {
            string nonQuery = $"UPDATE Empleada " +
                              $"SET Activo = 0 " +
                              $"WHERE ID = {pEmpleadaID}";

            return dao.EjecutarNonQuery(nonQuery) == 1;
        }

    }
}
