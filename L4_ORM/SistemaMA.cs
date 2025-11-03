using L2_BE;
using L5_DAO;
using Microsoft.Data.SqlClient;
using ServicioDeEncriptado;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static ServicioDeEncriptado.Encriptador;

namespace L4_ORM
{
    public static class SistemaMA
    {
        static DAO dao = new DAO();

        static readonly string rutaBackups = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");


        static SistemaMA()
        {
            
        }


        #region Usuarios

        /*Esta no es una manera incorrecta, pero sí es menos segura que usar un RNG (para key y iv) para cada operación de encriptado
         * Luego cada llave y vector de inicialización se guarda en la DB. 
         Si alguien tiene la llave, cagaste. Pero es un sistema para una estética, no es para la seguridad de el banco central*/
        /*Lo correcto sería esto en cada operación: 
          
            byte[] key = new byte[16];
            byte[] iv = new byte[16];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(key);
                rng.GetBytes(iv);
            }
        */

        public static readonly byte[] key = new byte[16] { 122, 145, 47, 101, 82, 3, 90, 17, 39, 84, 187, 83, 42, 171, 109, 140 };
        public static readonly byte[] iv = new byte[16] { 47, 86, 232, 141, 183, 79, 177, 173, 38, 102, 57, 40, 20, 68, 139, 54 };

        public static void AltaUsuario(UsuarioBE pUsuario)
        {
            string query = "INSERT INTO Usuario (Nombre, Contraseña, Bloqueado, Activo) " +
                           "VALUES (@Nombre, @Contraseña, 0, 1)";

            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Nombre", pUsuario.Nombre),
                new SqlParameter("@Contraseña", SqlDbType.VarBinary)
                {
                    Value = Encriptar(pUsuario.Contraseña, key, iv)
                }
            };

            dao.EjecutarNonQuery(query, parametros);
        }

        public static byte[] ObtenerContraseñaUsuario(int pID)
        {
            List<object[]> rows = dao.EjecutarQuery($"SELECT Contraseña FROM usuario WHERE ID = {pID}");
            object[] first = rows.FirstOrDefault();
            if (first == null || first[0] == DBNull.Value) return null;
            return (byte[])first[0];
        }

        public static void BajaUsuario(int pUsuarioID)
        {
            string nonQuery = $"UPDATE Usuario SET Activo = 0 " +
                              $"WHERE ID = ({pUsuarioID})";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void ReactivarUsuario(int pUsuarioID)
        {
            string nonQuery = $"UPDATE Usuario SET Activo = 1 " +
                              $"WHERE ID = ({pUsuarioID})";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void ModificarUsuario(UsuarioBE pUsuario)
        {
            string contraseña = Desencriptar(ObtenerContraseñaUsuario(pUsuario.ID), key, iv);

            if (pUsuario.Contraseña != contraseña)
                ModificarContraseñaUsuario(pUsuario);

            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Nombre", pUsuario.Nombre),
                new SqlParameter("@Bloqueado", Convert.ToInt32(pUsuario.Bloqueado)),
                new SqlParameter("@Activo", Convert.ToInt32(pUsuario.Activo)),
                new SqlParameter("@Intentos", pUsuario.IntentosFallidos),

            };

            string nonQuery = $"UPDATE Usuario SET Nombre = @Nombre, " +
                              $"Bloqueado = @Bloqueado, " +
                              $"Activo = @Activo, " +
                              $"IntentosFallidos = @Intentos " +
                              $"WHERE ID = {pUsuario.ID}";

           

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void ModificarContraseñaUsuario(UsuarioBE pUsuario)
        {
            string nonQuery = $"UPDATE Usuario SET Contraseña = @Contraseña WHERE ID = {pUsuario.ID}";

            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Contraseña", SqlDbType.VarBinary)
                {
                    Value = Encriptar(pUsuario.Contraseña, key, iv)
                }
            };

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static List<UsuarioBE> ConsultarUsuarios()
        {
            string query = $"SELECT * FROM Usuario";
            List<UsuarioBE> listaReturn = new List<UsuarioBE>();

            foreach (object[] usuario in dao.EjecutarQuery(query))
            {
                listaReturn.Add(new UsuarioBE(usuario, ConsultarRolesUsuario((int)usuario[0]), ConsultarPermisosMenuUsuario((int)usuario[0])));
            }

            return listaReturn;
        }

        #endregion


        #region Backups

        /// <summary>
        /// Ejecuta el comando en MSSQLS y retorna el nombre del Backup para que se inserte en la tabla 
        /// de la bitácora. 
        /// </summary>
        /// <returns></returns>
        public static void CrearBackup(UsuarioBE pUsuario)
        {
            if (!Directory.Exists(rutaBackups))
                Directory.CreateDirectory(rutaBackups);

            string archivoBackup = Path.Combine(rutaBackups,$"Backup_BellaMagnolia_{DateTime.Now:dd-MM-yyyy_HHmm}.bak");

            // 🟩 1️⃣ Comando BACKUP (solo opera sobre la BD actual)
            string queryBackup = @"
                                    BACKUP DATABASE [Bella_Magnolia]
                                    TO DISK = @archivoBackup
                                    WITH COPY_ONLY, NAME = @nombreBackup;
                                ";

                    var parametrosBackup = new List<SqlParameter>
            {
                new SqlParameter("@archivoBackup", archivoBackup),
                new SqlParameter("@nombreBackup", $"Backup de bella magnolia {DateTime.Now:yyyy-MM-dd_HHmm}")
            };

            dao.EjecutarNonQuery(queryBackup, parametrosBackup);

            // 🟩 2️⃣ Insertar en la bitácora (usando el nombre completo de la tabla)
            string queryBitacora = @"
                                INSERT INTO [Bitacora_Bella_Magnolia].[dbo].[EntradasBitacora]
                                    (UsuarioID, Operacion, Fecha, Hora)
                                VALUES
                                    (@usuarioID, @operacion, @fecha, @hora);
                            ";

            var parametrosBitacora = new List<SqlParameter>
            {
                new SqlParameter("@usuarioID", pUsuario.ID),
                new SqlParameter("@operacion", "Backup"),
                new SqlParameter("@fecha", DateTime.Now.ToString("yyyy-MM-dd")),
                new SqlParameter("@hora", DateTime.Now.ToString("HH:mm"))
            };

            dao.EjecutarNonQuery(queryBitacora, parametrosBitacora);
        }


        public static List<BitacoraBE> GetEntradasBitacora()
        {
            string query = "SELECT * FROM Bitacora_Bella_Magnolia.dbo.EntradasBitacora";

            List<BitacoraBE> listaReturn = new List<BitacoraBE>();

            foreach (object[] entrada in dao.EjecutarQuery(query))
            {
                UsuarioBE usuario = BuscarUsuario((int)entrada[2]);
                listaReturn.Add(new BitacoraBE(entrada, usuario));
            }

            return listaReturn;
        }

        public static UsuarioBE BuscarUsuario(int pID)
        {
            string query = $"SELECT * FROM Usuario WHERE ID = {pID}";

            object[] usuario = dao.EjecutarQuery(query).FirstOrDefault();

            if (usuario == null) 
                throw new Exception("Error al recuperar la información del usuario en Mapper.BuscarUsuario. El array de SQLServer es NULL");

            return new UsuarioBE(usuario);
        }

        public static string[] GetBackupsDisponibles()
        {
            string[] rutas = Directory.GetFiles(rutaBackups);

            int indiceRecorte = rutaBackups.Length;

            for (int i = 0; i < rutas.Length; i++)
            {
                rutas[i] = rutas[i].Substring(indiceRecorte);
            }
            return rutas;
        }

        public static void Restore(UsuarioBE pUsuario, string pRutaBackup)
        {
            // 🟩 Ejecutar el restore (usa conexión a master)
            dao.Restore(pRutaBackup);

            // 🟩 Registrar en bitácora
            string bitacoraQuery = @"
                                    INSERT INTO [Bitacora_Bella_Magnolia].[dbo].[EntradasBitacora]
                                        (UsuarioID, Operacion, Fecha, Hora)
                                    VALUES
                                        (@usuarioID, @operacion, @fecha, @hora);
                                ";

            var parametrosBitacora = new List<SqlParameter>
            {
                new SqlParameter("@usuarioID", pUsuario.ID),
                new SqlParameter("@operacion", "Restore"),
                new SqlParameter("@fecha", DateTime.Now.ToString("yyyy-MM-dd")),
                new SqlParameter("@hora", DateTime.Now.ToString("HH:mm"))
            };

            dao.EjecutarNonQuery(bitacoraQuery, parametrosBitacora);
        }


        #endregion

        #region Permisos

        public static void AsociarPermisoAlRol(int pRolID, int pPermisoID)
        {
            string nonQuery = "INSERT INTO PermisoComponente (PermisoPadreID, PermisoHijoID) " +
                              $"VALUES ({pRolID}, {pPermisoID})";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void DesasignarPermisoAlRol(int pPermisoID, int pRolID)
        {
            string nonQuery = "DELETE FROM PermisoComponente " +
                              $"WHERE PermisoPadreID = {pRolID} and  PermisoHijoID = {pPermisoID} ";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void DesasignarRolAUsuario(int pRolID, int pUsuarioID)
        {
            string nonQuery = "DELETE FROM PermisosUsuario " +
                              $"WHERE UsuarioID = {pUsuarioID} and PermisoID = {pRolID}";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void AltaRol(PermisoCompuestoBE pRol)
        {
            string nonQuery = "INSERT INTO Permiso (Nombre, Compuesto, Rol) " +
                              $"VALUES ('{pRol.Nombre}', 1, 1)";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void AsociarPermisoAlUsuario(int pPermisoID, int pUsuarioID)
        {
            string nonQuery = $"INSERT INTO PermisosUsuario (PermisoID, UsuarioID)" +
                              $"VALUES ({pPermisoID}, {pUsuarioID})";

            dao.EjecutarNonQuery(nonQuery);
        }
         
        public static void DesasignarPermisoAlUsuario(int pPermisoID, int pUsuarioID)
        {
            string nonQuery = $"DELETE FROM PermisosUsuario " +
                              $"WHERE PermisoID = {pPermisoID} and UsuarioID = {pUsuarioID}";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void ModificarNombreRol(Permiso pRol)
        {
            string nonQuery = $"UPDATE Permisos " +
                              $"SET Nombre = '{pRol.Nombre}' " +
                              $"WHERE ID = {pRol.ID}";

            dao.EjecutarNonQuery(nonQuery);
        }

        public static void BajaPermiso(int pPermisoID)
        {
            string deleteQuery = $"DELETE FROM PermisoComponente WHERE PermisoHijoID = {pPermisoID} or PermisoPadreID = {pPermisoID} " +
                                 $"DELETE FROM PermisosUsuario WHERE PermisoID = {pPermisoID} " +
                                 $"DELETE FROM Permiso where ID = {pPermisoID}";

            dao.EjecutarNonQuery(deleteQuery);
        }

        public static Permiso? BuscarPermiso(int pPermisoID)
        {
            List<object[]> permisos = dao.EjecutarQuery("Select * from Permiso");

            foreach (object[] permiso in permisos)
            {
                //id ==
                if ((int)permiso[0] == pPermisoID)
                {
                    //es rol
                    if ((bool)permiso[3])
                    {
                        return new PermisoCompuestoBE(permiso, ConsultarPermisosDeRol(pPermisoID));

                    }//es compuesto pero no es rol
                    else if ((bool)permiso[2])
                    {
                        return new PermisoCompuestoBE(permiso, ConsultarItemsDelMenu(pPermisoID));
                    }
                    else
                    {
                        return new PermisoSimpleBE(permiso);
                    }

                }
            }

            return null;
        }

        /// <summary>
        /// Devuelve los permisos item del menu
        /// </summary>
        /// <param name="pPermisoMenuID">El permiso Menu del cual se quieren sus items</param>
        /// <param name="pPermsisos">Lista de permisos de los cuales scar los items (más que nada para no ejecutar un query 2 veces)</param>
        /// <returns></returns>
        public static List<Permiso> ConsultarItemsDelMenu(int pPermisoMenuID)
        {
            List<Permiso> permisosItem = new List<Permiso>();

            string query = $"SELECT p.ID, p.Nombre, p.Compuesto, p.Rol " +
                           $"FROM Permiso p " +
                           $"INNER JOIN PermisoComponente pc " +
                           $"ON p.ID = pc.PermisoHijoID " +
                           $"WHERE pc.PermisoPadreID = {pPermisoMenuID}";

            List<object[]> permisosHijos = dao.EjecutarQuery(query);

            foreach (object[] permisoHijo in permisosHijos)
            {
                permisosItem.Add(new PermisoSimpleBE(permisoHijo));
            }
            return permisosItem;
        }

        private static List<PermisoCompuestoBE> ConsultarPermisosMenuUsuario(int pUsuarioID)
        {
            List<PermisoCompuestoBE> permisosMenuReturn = new List<PermisoCompuestoBE>();

            string query = $"SELECT p.ID, p.Nombre, p.Compuesto, p.Rol " +
                           $"FROM Permiso p " +
                           $"INNER JOIN PermisosUsuario pu " +
                           $"ON p.ID = pu.PermisoID " +
                           $"WHERE pu.UsuarioID = {pUsuarioID} and p.Rol = 0";

            foreach (object[] permisoMenu in dao.EjecutarQuery(query))
            {
                permisosMenuReturn.Add(new PermisoCompuestoBE(permisoMenu, ConsultarItemsDelMenu((int)permisoMenu[0])));
            }

            return permisosMenuReturn;
        }

        public static List<PermisoCompuestoBE> ConsultarPermisosYpermisosMenu()
        {
            List<PermisoCompuestoBE> permisoMenuReturn = new List<PermisoCompuestoBE>();
            List<Permiso> permisosMenuItem = new List<Permiso>();

            string queryPermisosMenu = "Select * from Permiso " +
                                       "where Compuesto = 1 and Rol = 0";

            foreach (object[] permiso in dao.EjecutarQuery(queryPermisosMenu))
            {
                permisosMenuItem = new List<Permiso>();

                string queryPermisosSimples = $"SELECT p.ID, p.Nombre, p.Compuesto, p.Rol " +
                                              $"FROM Permiso p " +
                                              $"Inner Join PermisoComponente pc " +
                                              $"ON p.ID =  pc.PermisoHijoID " +
                                              $"where pc.PermisoPadreID = {(int)permiso[0]}";

                foreach (object[] permisoItem in dao.EjecutarQuery(queryPermisosSimples))
                {
                    permisosMenuItem.Add(new PermisoSimpleBE(permisoItem));
                }

                permisoMenuReturn.Add(new PermisoCompuestoBE(permiso, permisosMenuItem));
            }

            return permisoMenuReturn;
        }

        public static List<PermisoCompuestoBE> ConsultarRoles()
        {
            List<PermisoCompuestoBE> rolesReturn = new List<PermisoCompuestoBE>();

            string query = $"Select * from Permiso where Rol = 1";

            foreach (object[] rol  in dao.EjecutarQuery(query))
            {
                rolesReturn.Add(new PermisoCompuestoBE(rol, ConsultarPermisosDeRol((int)rol[0])));
            }

            return rolesReturn;
        }

        public static List<PermisoCompuestoBE> ConsultarRolesUsuario(int pUsuarioID)
        {

            string query = $"SELECT p.ID, p.Nombre, p.Compuesto, p.Rol " +
                           $"FROM Permiso p " +
                           $"Inner Join PermisosUsuario pu " +
                           $"ON p.ID =  pu.PermisoID " +
                           $"where pu.UsuarioID = {pUsuarioID} and p.Rol = 1";

            List<object[]> rolesUsuario = dao.EjecutarQuery(query);


            List<PermisoCompuestoBE> rolesReturn = new List<PermisoCompuestoBE>();
            foreach (object[] rol in rolesUsuario)
            {
                rolesReturn.Add(new PermisoCompuestoBE(rol, ConsultarPermisosDeRol((int)rol[0])));
            }

            return rolesReturn;
        }

        public static List<Permiso> ConsultarRolesYPermisosDelUsuario(int pUsuarioID)
        {
            List<Permiso> permisosReturn = new List<Permiso>();
            List<PermisoCompuestoBE> roles = ConsultarRolesUsuario(pUsuarioID);
            List<PermisoCompuestoBE> permisosMenu = ConsultarPermisosMenuUsuario(pUsuarioID);

            permisosReturn.AddRange(roles);
            permisosReturn.AddRange(permisosMenu);

            return permisosReturn;

        }

        public static List<Permiso> ConsultarPermisosDeRol(int pRolID)
        {

            List<Permiso> permisosMenu = new List<Permiso>();

            string query =  $"SELECT p.ID, p.Nombre, p.Compuesto, p.Rol " +
                            $"FROM Permiso p " +
                            $"INNER JOIN PermisoComponente pc " +
                            $"ON p.ID = pc.PermisoHijoID " +
                            $"WHERE pc.PermisoPadreID = {pRolID}";

            List<object[]> menusDelRol = dao.EjecutarQuery(query);

            foreach (object[] permiso in menusDelRol)
            {
                permisosMenu.Add(new PermisoCompuestoBE(permiso, ConsultarItemsDelMenu((int)permiso[0])));
            }

            return permisosMenu;

        }

        public static void ActualizarIntentosFallidos(UsuarioBE pUsuario)
        {
            string nonQuery = $"UPDATE Usuario SET IntentosFallidos = @IntentosFallidos WHERE ID = {pUsuario.ID}";

            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@IntentosFallidos", pUsuario.IntentosFallidos)

            };

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void BloquearDesbloquearUsuario(UsuarioBE pUsuario)
        {
            string nonQuery = $"UPDATE Usuario SET Bloqueado = @Bloqueado WHERE ID = {pUsuario.ID}";

            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Bloqueado", pUsuario.Bloqueado)

            };

            dao.EjecutarNonQuery(nonQuery, parametros);
        }



        #endregion



    }
}
