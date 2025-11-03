using L2_BE;
using L5_DAO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_ORM
{
    public static class ServicioMA
    {
        static DAO dao = new DAO();
        static ServicioMA()
        {
           

        }

        #region ABMC

        public static int AltaServicio(ServicioBE  pServicio)
        {
            string pNonQuery = $"INSERT INTO Servicio (NumeroServicio, Nombre, Precio, Descripcion, Activo) " +
                               $"VALUES ('{pServicio.Numero}', '{pServicio.Nombre}', {pServicio.Precio}, '{pServicio.Descripcion}' , 1 )";

            return dao.EjecutarNonQuery(pNonQuery);
        }

        public static int ModificarServicio(ServicioBE pServicio)
        {
            string pNonQuery = "UPDATE Servicio " +
                               "SET " +
                              $"Nombre = '{pServicio.Nombre}'," +
                              $"Precio = '{pServicio.Precio}'," +
                              $"Descripcion = '{pServicio.Descripcion}', " +
                              $"Activo = '{pServicio.Activo}' " +
                              $"WHERE ID = {pServicio.ID}";

            return dao.EjecutarNonQuery(pNonQuery);
        }

        public static List<ServicioBE> ConsultarServicios()
        {
            string query = $"Select * from Servicio";
            List<ServicioBE> listaReturn = new List<ServicioBE>();

            foreach (object[] array in dao.EjecutarQuery(query))
            {
                listaReturn.Add(new ServicioBE(array));
            }

            return listaReturn;
        }

        public static ServicioBE? BuscarServicio(int pIdServicio)
        {
            string query = $"Select * FROM Servicio WHERE ID = {pIdServicio}";
            ServicioBE servicioReturn = new ServicioBE();

            if (dao.EjecutarQuery(query).Count > 0)
            {
                object[] respuesta = dao.EjecutarQuery(query).First();

                servicioReturn = new ServicioBE(respuesta);
            }

            return servicioReturn;
        }

        public static bool BajaServicio(int pIdServicio)
        {
            string nonQuery = $"UPDATE Servicio " +
                              $"SET Activo = 0 " +
                              $"WHERE ID = {pIdServicio}";

            return dao.EjecutarNonQuery(nonQuery) == 1;
        }


        #endregion
    }
}
