using L2_BE;
using L5_DAO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace L4_ORM
{

    public class ComboMA
    {
        static DAO dao = new DAO();
        
        static ComboMA()
        {
        }

        public static void Alta(ComboBE pCombo)
        {
            // 1️⃣ Armar la consulta principal para Combo
            string queryCombo = @"INSERT INTO Combo (Numero, Nombre, Activo)
                                  VALUES (@Numero, @Nombre, @Activo);";

            List<SqlParameter> parametrosCombo = new List<SqlParameter>
            {
                new SqlParameter("@Numero", pCombo.Numero),
                new SqlParameter("@Nombre", pCombo.Nombre),
                new SqlParameter("@Activo", true)
            };

            // 2️⃣ Armar la consulta para los servicios del combo
            StringBuilder sbServicios = new StringBuilder();
            List<SqlParameter> parametrosServicios = new List<SqlParameter>();

            if (pCombo.Servicios != null && pCombo.Servicios.Count > 0)
            {
                sbServicios.Append("INSERT INTO ServiciosCombo (ComboID, ServicioID) VALUES ");
                for (int i = 0; i < pCombo.Servicios.Count; i++)
                {
                    sbServicios.Append($"(@ComboID, @id{i}),");
                    parametrosServicios.Add(new SqlParameter($"@id{i}", pCombo.Servicios[i].ID));
                }
                sbServicios.Length--; // quitar coma final
                parametrosServicios.Add(new SqlParameter("@ComboID", 0)); // valor temporal, se reemplazará luego
            }

            // 3️⃣ Usar EjecutarTransaction del DAO
            // Primero, insertamos el Combo y obtenemos su ID con EjecutarScalar fuera de la lista
            string queryScalar = queryCombo + " SELECT SCOPE_IDENTITY();";
            int comboID = dao.EjecutarScalar(queryScalar, parametrosCombo);

            // Actualizar el parámetro del ComboID en la lista de servicios
            if (parametrosServicios.Count > 0)
                parametrosServicios.First(p => p.ParameterName == "@ComboID").Value = comboID;

            // Crear lista de operaciones
            var operaciones = new List<(string, List<SqlParameter>)>();

            if (parametrosServicios.Count > 0)
                operaciones.Add((sbServicios.ToString(), parametrosServicios));

            // Ejecutar la transacción
            dao.EjecutarTransaction(operaciones);

            // Actualizar el objeto en memoria
            pCombo.ID = comboID;
        }



        //TODO: Si al final no uso el combo para recuperar la información de la factura, dar de eliminar las tablas en lugar de baja lógica.

        public static void Baja(int pIdCombo)
        {
            List<SqlParameter> parametro = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pIdCombo)
            };

            string nonQuery = $"UPDATE Combo " +
                              $"SET Activo = 0 " +
                              $"WHERE ID = @ID"; 

            dao.EjecutarNonQuery(nonQuery, parametro);
        }

        public static void Modificar(ComboBE pCombo)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pCombo.ID),
                new SqlParameter($"@Nombre", pCombo.Nombre),

            };

            string nonQuery = $"UPDATE Combo " +
                              $"SET " +
                              $"Nombre = @Nombre " +
                              $"WHERE ID = @ID";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static List<ComboBE> ConsultarCombos()
        {
            List<ComboBE> listaReturn = new List<ComboBE>();
            List<ServicioBE> serviciosCombo;         

            string query = $"SELECT * FROM Combo where Activo = 1";

            foreach (object[] combo in dao.EjecutarQuery(query))
            {
                serviciosCombo = new List<ServicioBE>();

                string queryServiciosCombo = $"SELECT * " +
                                             $"FROM Servicio s " +
                                             $"INNER JOIN ServiciosCombo sc " +
                                             $"ON s.ID = sc.ServicioID " +
                                             $"WHERE sc.ComboID = {combo[0]}";

                foreach (object[] servicio in dao.EjecutarQuery(queryServiciosCombo))
                {

                    serviciosCombo.Add(new ServicioBE(servicio));
                }

                listaReturn.Add(new ComboBE(combo, serviciosCombo));
            }

            return listaReturn;
        }

        public static int ClientesConComboVinculado(int idCombo)
        {
            List<SqlParameter> parametros = new List<SqlParameter> { new SqlParameter("@ID", idCombo) };
            string query = $"SELECT COUNT(*) FROM CombosCliente WHERE ComboID = @ID";
            return dao.EjecutarScalar(query, parametros);
        }


        /// <summary>
        /// Retorna el combo ACTIVO del cliente junto a sus serivicios y el "Consumido" de cada uno de ellos.
        /// Si no encuentra un combo del cliente, devuelve null;
        /// </summary>
        /// <param name="pIdCliente"></param>
        /// <returns></returns>
        public static ComboBE? BuscarComboCliente(int pIdCliente)
        {
            List<SqlParameter> parametros = new List<SqlParameter> 
            {
                new SqlParameter("@ClienteID", pIdCliente) 
            };

            string query = $"SELECT * " +
                           $"FROM Combo c " +
                           $"INNER JOIN CombosCliente cc " +
                           $"ON c.ID = cc.ComboID " +
                           $"WHERE cc.ClienteID = @ClienteID AND c.Activo = 1";


            //me traigo el combo del cliente
            object[] comboCliente = dao.EjecutarQuery(query, parametros).FirstOrDefault();

            //Si tiene combo, entonces busco los servicios del combo
            if(comboCliente != null)
            {
                List<SqlParameter> parametros2 = new List<SqlParameter>
                {
                    new SqlParameter("@ClienteID", pIdCliente),
                    new SqlParameter("@ComboID", Convert.ToInt32(comboCliente[0]))
                 };

                List<ServicioBE> serviciosComboCliente = new List<ServicioBE>();

                query = $"SELECT s.ID, s.NumeroServicio, s.Nombre, s.Descripcion, s.Precio, s.Activo, scc.Consumido " +
                        $"FROM Servicio s " +
                        $"INNER JOIN ServiciosComboCliente scc " +
                        $"ON s.ID = scc.ServicioID " +
                        $"WHERE scc.ClienteID = @ClienteID AND scc.ComboID = @ComboID";


                List<ServicioBE> serivicosDelCombo = MappearServiciosCombo(dao.EjecutarQuery(query, parametros2));

                return new ComboBE(comboCliente, serivicosDelCombo);
            }

            return null;
            
        }

        public static List<ServicioBE> MappearServiciosCombo(List<Object[]> pRespuestaSQL)
        {
            List<ServicioBE> serviciosReturn = new List<ServicioBE>();

            if(pRespuestaSQL != null && pRespuestaSQL.Count > 0)
            {

                foreach (Object[] servicio in pRespuestaSQL)
                {
                    serviciosReturn.Add(new ServicioBE(servicio));
                }
            }

            return serviciosReturn;
        }

        public static void AsignarComboCliente(ComboBE pCombo, ClienteBE pCliente)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ComboID", pCombo.ID),
                new SqlParameter("@ClienteID", pCliente.ID),
            };

            string nonQuery = "INSERT INTO CombosCliente (ComboID, ClienteID)" +
                              "VALUES (@ComboID, @ClienteID)";

            dao.EjecutarNonQuery(nonQuery, parametros);

            //Insertar todos los ServiciosComboCliente
            StringBuilder sbServicios = new StringBuilder();
            List<SqlParameter> parametrosServicios = new List<SqlParameter> 
            {
                new SqlParameter("@ComboID", pCombo.ID ),
                new SqlParameter("@ClienteID", pCliente.ID)
            };

            if (pCombo.Servicios != null && pCombo.Servicios.Count > 0)
            {

                sbServicios.Append("INSERT INTO ServiciosComboCliente (ComboID, ServicioID, ClienteID, Consumido) VALUES ");

                for (int i = 0; i < pCombo.Servicios.Count; i++)
                {                 
                    sbServicios.Append($"(@ComboID, @ServicioID{i}, @ClienteID, 0),");

                    parametrosServicios.Add(new SqlParameter($"@ServicioID{i}", pCombo.Servicios[i].ID));
                }
                sbServicios.Length--; // quitar coma final

            }
            if (sbServicios.Length > 0)
                dao.EjecutarNonQuery(sbServicios.ToString(), parametrosServicios);

        }

        public static void DesvincularComboCliente(ClienteBE? pCliente)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            { 
               new SqlParameter("@ClienteID", pCliente.ID),
            };

            string nonQuery = "DELETE FROM CombosCliente WHERE ClienteID = @ClienteID; DELETE FROM ServiciosComboCliente WHERE ClienteID = @ClienteID";
            

            dao.EjecutarNonQuery(nonQuery, parametros);

        }

        public static int ConsumirCombo(List<int> idServiciosConsumir, int comboID, int clienteID)
        {
            StringBuilder sb = new StringBuilder();
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ComboID", comboID),
                new SqlParameter("@ClienteID", clienteID)
            };

            for (int i = 0; i < idServiciosConsumir.Count; i++)
            {
                string paramName = "@id" + i;
                sb.Append(paramName + ", ");
                parametros.Add(new SqlParameter(paramName, idServiciosConsumir[i]));
            }

            // Quitar la coma y espacio final
            if (sb.Length > 2)
                sb.Length -= 2;

            string nonQuery = $@"
                                UPDATE ServiciosComboCliente
                                SET Consumido = 1
                                WHERE ComboID = @ComboID
                                AND ClienteID = @ClienteID
                                AND ServicioID IN ({sb});
                                ";

            return dao.EjecutarNonQuery(nonQuery, parametros);

        }

        public static void ResetConsumos(MembresiaBE membresia, ComboBE combo)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ComboID", combo.ID),
                new SqlParameter("@ClienteID", membresia.Cliente.ID)
            };

            string nonQuery = "UPDATE ServiciosComboCliente "+
                              "SET Consumido = 0 "+
                              "WHERE ClienteID = @ClienteID "+
                              "AND ComboID = @ComboID;";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }
    }
}
