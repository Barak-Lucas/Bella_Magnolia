using L2_BE;
using EstadosTurno = L2_BE.TurnoBE.EstadosTurno;
using EstadosRecordatorio = L2_BE.TurnoBE.EstadosRecordatorio;
using L4_ORM;
using static GeneradoresDeNumero.GeneradoresDeNumero;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_BL
{
    public class TurnoBL
    {


        public TurnoBL()
        {
         
        }

        /// <summary>
        /// Da de alta un turno. 
        /// </summary>
        /// <param name="pTurno"> Turno a dar de alta</param>
        /// <returns>NULL si se da de alta el turno exitosamente o TurnoBE si ya existía un turno pendiente</returns>
        public TurnoBE? Alta(TurnoBE pTurno)
        {
            TurnoBE turnoExistente = FechaHoraOcupada(pTurno);
            if (turnoExistente != null)
                return turnoExistente;

            pTurno.NumeroTurno = GenerarNumeroTurno();
            TurnoMA.AltaTurno(pTurno);
            return null;
        }

        public int Baja(int pIdTurno)
        {
            return TurnoMA.BajaTurno(pIdTurno);
        }

        public int Baja(List<int> pListaIDs)
        {
            return TurnoMA.BajaTurno(pListaIDs);
        }

        public int Modificar(int pTurnoID, TurnoBE pNuevosDatos)
        {
            return TurnoMA.ModificarTurno(pTurnoID,pNuevosDatos);
        }

        public int ModificarEstadosRecordatorios(List<int> pTurnosID, EstadosRecordatorio pNuevoEstado)
        {
            return TurnoMA.ModificarEstadosRecordatorios(pTurnosID, pNuevoEstado);
        }

        /// <summary>
        /// Devuelve todos los turnos, indistinto de su estado.
        /// </summary>
        /// <returns></returns>
        public List<TurnoBE> ConsultarTurnos()
        {
            List<TurnoBE> listaReturn = new List<TurnoBE>();

            return TurnoMA.ConsultarTurnos();
        }

        public List<TurnoBE> ConsultarTurnosPendientes()
        {
            return ConsultarTurnos().Where(t => t.Estado == EstadosTurno.Pendiente).ToList();
        }

        public TurnoBE BuscarTurno(int pIdTurno)
        {
            return TurnoMA.BuscarTurno(pIdTurno);
        }

        public int CambiarEstadoTurno(List<int> pIdTurnos, EstadosTurno pEstado)
        {
            return TurnoMA.CambiarEstadoTurnos(pIdTurnos, pEstado);
        }

        /// <summary>
        /// Consulta si la fecha y hora del turno que se quiere dar de alta ya está ocupada.
        /// </summary>
        /// <param name="pTurno">Turno que se desea dar de alta</param>
        /// <returns>El turno encontrado con esa fecha y hora o null si no encuentra ningún turno</returns>
        public TurnoBE? FechaHoraOcupada(TurnoBE pTurno)
        {
            TurnoBE? turnoExistente = ConsultarTurnos().Find
                (
                    t => t.Estado == EstadosTurno.Pendiente &&
                    t.Fecha == pTurno.Fecha &&
                    t.Hora == pTurno.Hora &&
                    t.Servicio.ToString() == pTurno.Servicio.ToString() &&
                    t.Empleada.ToString() == pTurno.Empleada.ToString()
                );

            return turnoExistente == null ? null : turnoExistente;
        }

        public List<TurnoBE>? ConsultarTurnosRealizados()
        {
            return ConsultarTurnos().Where(t => t.Estado == EstadosTurno.Realizado).ToList();
        }

        public int CobrarTurnos(List<int> idTurnosCobrar, EstadosTurno pEstado)
        {
           return TurnoMA.CambiarEstadoTurnos(idTurnosCobrar, pEstado);
        }

        public void LimpiarHistorial()
        {
            TurnoMA.LimpiarHistorial();
        }
    }
}
