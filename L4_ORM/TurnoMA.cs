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
    public static class TurnoMA
    {
        static DAO dao = new DAO();

        static TurnoMA()
        {

        }

        public static int AltaTurno(TurnoBE pTurno)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ClienteID", pTurno.Cliente.ID),
                new SqlParameter($"@ServicioID", pTurno.Servicio.ID),
                new SqlParameter($"@NumeroTurno", pTurno.NumeroTurno),
                new SqlParameter($"@Fecha", pTurno.Fecha),
                new SqlParameter($"@Hora", pTurno.Hora),
                new SqlParameter($"@Estado", "Pendiente"),
                new SqlParameter($"@Recordatorio", "Pendiente"),
                new SqlParameter($"@EmpleadaID", pTurno.Empleada.ID),
            };

            string pNonQuery = $"INSERT INTO Turno (FKclienteID, FKservicioID, NumeroTurno, Fecha, Hora, Estado, Recordatorio, FKempleadaID) " +
                               $"VALUES (@ClienteID, @ServicioID, @NumeroTurno, @Fecha, @Hora, @Estado, @Recordatorio, @EmpleadaID)";

            return dao.EjecutarNonQuery(pNonQuery, parametros);
        }

        public static int BajaTurno(int pIdTurno)
        {
            string nonQuery = $"UPDATE Turno " +
                              $"SET ESTADO = Eliminado " +
                              $"WHERE ID = {pIdTurno}";

            return dao.EjecutarNonQuery(nonQuery);
        }

        public static int BajaTurno(List<int> pListaIDs)
        {
            string nonQuery = $"UPDATE Turno " +
                              $"SET ESTADO = Eliminado " +
                              $"WHERE ID IN (";


            foreach (int id in pListaIDs)
            {
                nonQuery += $"{id} ,";
            }

            nonQuery = nonQuery.Remove(nonQuery.Length - 1, 1);
            nonQuery += ')';

            return dao.EjecutarNonQuery(nonQuery);
        }

        public static TurnoBE BuscarTurno(int pIdTurno)
        {
            string query = $"SELECT * FROM Turno WHERE ID = {pIdTurno}";

            object[] turno = dao.EjecutarQuery(query).FirstOrDefault();

            ClienteBE cliente = ClienteMA.ConsultarClientes().Find(c => c.ID == Convert.ToInt32(turno[1]));
            ServicioBE servicio = ServicioMA.BuscarServicio(Convert.ToInt32(turno[2]));
            EmpleadaBE empleada = EmpleadaMA.BuscarEmpleada(Convert.ToInt32(turno[8]));

            TurnoBE turnoReturn = new TurnoBE(turno, empleada, cliente, servicio);
            
            return turnoReturn;
        }

        public static int CambiarEstadoTurnos(List<int> pIdTurnos, TurnoBE.EstadosTurno pEstado)
        { 
            if (pIdTurnos == null || pIdTurnos.Count == 0)
                return 0;

            // 1️⃣ Generar los parámetros de IDs
            List<SqlParameter> parametrosIds = pIdTurnos.Select((id, i) => new SqlParameter($"@id{i}", id)).ToList();

            // 2️⃣ Crear parámetro para el nuevo estado
            SqlParameter paramEstado = new SqlParameter("@estado", pEstado.ToString());

            // 3️⃣ Unir nombres de parámetros de ID
            string idsJoin = string.Join(", ", parametrosIds.Select(p => p.ParameterName));

            // 4️⃣ Construir query
            string nonQuery = $@"UPDATE Turno
                                 SET Estado = @estado
                                 WHERE ID IN ({idsJoin})";

            // 5️⃣ Agregar el parámetro de estado al final
            parametrosIds.Add(paramEstado);

            // 6️⃣ Ejecutar
            return dao.EjecutarNonQuery(nonQuery, parametrosIds);
        }


        public static List<TurnoBE> ConsultarTurnos()
        {
            string query = "SELECT * FROM Turno " +
                           "WHERE NOT ESTADO = 'Eliminado'";
            List<TurnoBE> listaReturn = new List<TurnoBE>();

            foreach (object[] turno in dao.EjecutarQuery(query))
            {
                var cliente =  ClienteMA.ConsultarClientes().Find(c => c.ID == Convert.ToInt32(turno[1]));
                var servicio = ServicioMA.BuscarServicio(Convert.ToInt32(turno[2]));
                var empleada = EmpleadaMA.BuscarEmpleada(Convert.ToInt32(turno[8]));

                listaReturn.Add(new TurnoBE(turno, empleada, cliente, servicio));
            }

            return listaReturn;
        }

        public static void LimpiarHistorial()
        {
            string query = "UPDATE Turno set ESTADO = 'Eliminado' " +
                           "WHERE ESTADO NOT IN ('Pendiente', 'Realizado')";
            dao.EjecutarNonQuery(query);
        }

        public static int ModificarEstadosRecordatorios(List<int> pIdTurnos, TurnoBE.EstadosRecordatorio pNuevoEstado)
        { 
            if (pIdTurnos == null || pIdTurnos.Count == 0)
                return 0;

            // 1️⃣ Generar los parámetros de IDs
            List<SqlParameter> parametrosIds = pIdTurnos.Select((id, i) => new SqlParameter($"@id{i}", id)).ToList();

            // 2️⃣ Crear parámetro para el nuevo estado
            SqlParameter paramEstado = new SqlParameter("@estado", pNuevoEstado);

            // 3️⃣ Unir nombres de parámetros de ID
            string idsJoin = string.Join(", ", parametrosIds.Select(p => p.ParameterName));

            // 4️⃣ Construir query
            string nonQuery = $@"
                                UPDATE Turno
                                SET Recordatorio = @estado
                                WHERE ID IN ({idsJoin})";

            // 5️⃣ Agregar el parámetro de estado al final
            parametrosIds.Add(paramEstado);

            // 6️⃣ Ejecutar
            return dao.EjecutarNonQuery(nonQuery, parametrosIds);
        }

        public static int ModificarTurno(int pTurnoID, TurnoBE pTurno)
        {

            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter($"@ClienteID", pTurno.Cliente.ID),
                new SqlParameter($"@ServicioID", pTurno.Servicio.ID),
                new SqlParameter($"@NumeroTurno", pTurno.NumeroTurno),
                new SqlParameter($"@Fecha", pTurno.Fecha),
                new SqlParameter($"@Hora", pTurno.Hora),
                new SqlParameter($"@EmpleadaID", pTurno.Empleada.ID),
            };

            string pNonQuery = $"UPDATE Turno " +
                               $"SET " +
                               $"FKclienteID = @ClienteID, " +
                               $"FKservicioID = @ServicioID, " +
                               $"NumeroTurno = @NumeroTurno, " +
                               $"Fecha = @Fecha, " +
                               $"Hora = @Hora," +
                               $"FKempleadaID = @EmpleadaID";

            return dao.EjecutarNonQuery(pNonQuery, parametros);
        }
    }
}
