using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L5_DAO;
using L2_BE;
using Microsoft.Data.SqlClient;

namespace L4_ORM
{
    public static  class ClienteMA
    {
        static DAO dao = new DAO();

        static ClienteMA()
        {          
        }

        #region ABMC

        public static int AltaCliente(ClienteBE pCliente)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@Numero", pCliente.Numero),
                new SqlParameter($"@Nombre", pCliente.Nombre),
                new SqlParameter($"@Apellido", pCliente.Apellido),
                new SqlParameter($"@DNI", pCliente.DNI),
                new SqlParameter($"@WhatsApp", pCliente.WhatsApp),
                new SqlParameter($"@Nacimiento", pCliente.Nacimiento),
                new SqlParameter($"@Activo", pCliente.Activo),

            };

            string nonQuery = $"INSERT INTO Cliente (Numero, Nombre, Apellido, DNI, WhatsApp, Nacimiento, Activo) " +
                              $"VALUES (@Numero, @Nombre, @Apellido, @DNI, @WhatsApp, @Nacimiento, @Activo) ";

            return dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static int ModificarCliente(ClienteBE pCliente)
        {
 
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ID", pCliente.ID),
                new SqlParameter($"@Nombre", pCliente.Nombre),
                new SqlParameter($"@Apellido", pCliente.Apellido),
                new SqlParameter($"@DNI", pCliente.DNI),
                new SqlParameter($"@WhatsApp", pCliente.WhatsApp),
                new SqlParameter($"@Nacimiento", pCliente.Nacimiento),
                new SqlParameter($"@Activo", pCliente.Activo),
            };

            string pNonQuery = "UPDATE Cliente " +
                                "SET " +
                                $"Nombre = @Nombre, " +
                                $"Apellido = @Apellido, " +
                                $"DNI = @DNI, " +
                                $"WhatsApp = @WhatsApp, " +
                                $"Nacimiento = @Nacimiento, " +
                                $"Activo = @Activo " +
                                $"WHERE ID = @ID ";

            return dao.EjecutarNonQuery(pNonQuery, parametros);
        }

        /// <summary>
        /// Ojalá alguien me perdone por haber hecho esto.
        /// </summary>
        /// <returns></returns>
        public static List<ClienteBE> ConsultarClientes()
        {
            //Esto que están a punto de ver es una decisión de diseño (si es que se le puede llamar así a este bloque de código esquizo) tomada
            //por no querer perder más tiempo resolviendolo de una manera más legible. 
            //Lo importante es que funciona (por ahora).

            //Primero me traigo los clientes
            string query = $"Select * from Cliente";

            List<ClienteBE> listaReturn = new List<ClienteBE>();
            List<MembresiaBE> membresias = new List<MembresiaBE>();

            foreach (object[] array in dao.EjecutarQuery(query))
            {
                ClienteBE cliente = new ClienteBE(array);
                listaReturn.Add(cliente);
            }

            //Luego, para no generar un bucle que desate un StackOverflow.com/, no recurro a mapear las membresías del cliente para saber si es VIP en MembresiaMA
            //y decido hacerlo acá.
            //Y sí, no hace falta que mapee las membresías en una lista y luego busque si el cliente tiene una desde esa lista, pero es un sistema para una estética, 
            //no es la nasa con millones de tablas. No se preocupen, todo va a estar bien. 
            //Creo...
            string membresiaQuery = "SELECT * FROM MembresiaVIP";
            string queryMemb = "SELECT * FROM MembresiaVIP";
            List<object[]> membresiaObjets = dao.EjecutarQuery(membresiaQuery);

            foreach (object[] membresia in membresiaObjets)
            {
                ClienteBE cliente = listaReturn.Find(x => x.ID == Convert.ToInt32(membresia[2]));
                membresias.Add(new MembresiaBE(membresia, cliente));
            }

            foreach (ClienteBE cliente in listaReturn)
            {
                MembresiaBE membresiaCliente = membresias.Find(m => m.Cliente.ID == cliente.ID);

                if (membresiaCliente != null)
                {
                    TimeSpan diferencia = Convert.ToDateTime(membresiaCliente.Vencimiento.ToString()) - DateTime.Now;
                    int diasRestantes = diferencia.Days;

                    if (diasRestantes >= 0)
                        cliente.VIP = true;
                    else
                        cliente.VIP = false;
                }
            }

            return listaReturn;
        }

        public static bool BajaCliente(int pIdCliente)
        {
            string nonQuery = $"UPDATE Cliente " +
                              $"SET Activo = 0 " +
                              $"WHERE ID = {pIdCliente}";

            return dao.EjecutarNonQuery(nonQuery) == 1;
        }


        #endregion
    }
}
