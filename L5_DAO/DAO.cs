using Microsoft.Data.SqlClient;

namespace L5_DAO
{
    public class DAO
    {
        readonly string cadenaConexion = "Data Source=DESKTOP-PP4TREA;Initial Catalog=Bella_Magnolia;Integrated Security=True;Trust Server Certificate=True;";
        public DAO()
        {
           
        }

        public List<object[]> EjecutarQuery(string pQuery)
        {

            List<object[]> listaReturn = new List<object[]>();

            using (SqlConnection connection = new SqlConnection(cadenaConexion)) //Desde C# 8.0 se pueden encadenar usings usando esta sintaxis abreviada
            using (SqlCommand command = new SqlCommand(pQuery, connection))   //internamente tiene llaves. Se pueden usar llaves, solo queda más identado
            {
                //abrir connection
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        //Crear un array por objeto. Tamaño del array = cantidad de campos
                        object[] respuesta = new object[reader.FieldCount];
                        //Completar el array con los valores
                        reader.GetValues(respuesta);
                        //añadirlos a la lista de objetos a devolver
                        listaReturn.Add(respuesta);
                    }
                }
            }        
            return listaReturn;
                                  
        }

        public List<object[]> EjecutarQuery(string pQuery, List<SqlParameter> pParametros)
        {

            List<object[]> listaReturn = new List<object[]>();

            using (SqlConnection connection = new SqlConnection(cadenaConexion)) //Desde C# 8.0 se pueden encadenar usings usando esta sintaxis abreviada
            using (SqlCommand command = new SqlCommand(pQuery, connection))   //internamente tiene llaves. Se pueden usar llaves, solo queda más identado
            {
                command.Parameters.AddRange(pParametros.ToArray());
                //abrir connection
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        //Crear un array por objeto. Tamaño del array = cantidad de campos
                        object[] respuesta = new object[reader.FieldCount];
                        //Completar el array con los valores
                        reader.GetValues(respuesta);
                        //añadirlos a la lista de objetos a devolver
                        listaReturn.Add(respuesta);
                    }
                }
            }
            return listaReturn;

        }


        /// <summary>
        /// NonQuery sin parámetros xd
        /// </summary>
        /// <param name="pNonQuery"></param>
        /// <returns></returns>
        public int EjecutarNonQuery(string pNonQuery)
        {
            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            using (SqlCommand command = new SqlCommand(pNonQuery, connection))
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected;
            }
        }

        /// <summary>
        /// NonQuery con parámetros xd
        /// </summary>
        /// <param name="pNonQuery"></param>
        /// <param name="pParametros"></param>
        /// <returns></returns>
        public int EjecutarNonQuery(string pNonQuery, List<SqlParameter> pParametros)
        {
            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            using (SqlCommand command = new SqlCommand(pNonQuery, connection))
            {
                command.Parameters.AddRange(pParametros.ToArray());

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected;
            }
        }

        public int EjecutarScalar(string pQuery, List<SqlParameter> pParametros)
        {
            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            using (SqlCommand command = new SqlCommand(pQuery, connection))
            {
                if (pParametros != null)
                    command.Parameters.AddRange(pParametros.ToArray());

                connection.Open();
                object result = command.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="operaciones">Es una lista de TUPLAS. Es una estructura ligera</param>
        public void EjecutarTransaction(List<(string Query, List<SqlParameter> Parametros)> operaciones)
        {
            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach ((string Query, List<SqlParameter> Parametros) op in operaciones)
                        {
                            using (SqlCommand command = new SqlCommand(op.Query, connection, transaction))
                            {
                                if (op.Parametros != null)
                                    command.Parameters.AddRange(op.Parametros.ToArray());
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }



        public void Restore(string pRutaBackup)
        {
            string masterConnectionString = "Data Source=DESKTOP-PP4TREA;Initial Catalog=master;Integrated Security=True;Trust Server Certificate=True;";

            string restoreQuery = @"
                                    ALTER DATABASE [Bella_Magnolia] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

                                    RESTORE DATABASE [Bella_Magnolia]
                                    FROM DISK = @rutaBackup
                                    WITH REPLACE, RECOVERY;

                                    ALTER DATABASE [Bella_Magnolia] SET MULTI_USER;
                                    ";
                
            using (SqlConnection connection = new SqlConnection(masterConnectionString))
            using (SqlCommand command = new SqlCommand(restoreQuery, connection))
            {
                command.Parameters.AddWithValue("@rutaBackup", pRutaBackup);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
