using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Reflection.PortableExecutable;
using System.Reflection.Metadata.Ecma335;

namespace L2_BE
{
    public class TurnoBE : Entidad, ICloneable
    {
        public string NumeroTurno { get; set; }

        /// <summary>
        /// El servicio del turno
        /// </summary>
        public ServicioBE Servicio { get; set; }

        /// <summary>
        /// El cliente que tiene el turno
        /// </summary>
        public ClienteBE Cliente { get; set; }

        public EmpleadaBE Empleada { get; set; }


        public DateOnly Fecha { get; set; }

        public TimeOnly Hora { get; set; }

        public EstadosTurno Estado { get; set; }

        public EstadosRecordatorio Recordatorio { get; set; }


        public TurnoBE(ServicioBE pServicio, DateOnly pFecha, TimeOnly pHora)
        {
            this.Servicio = pServicio;
            this.Fecha = pFecha;
            this.Hora = pHora;
            this.Estado = 0;
            this.Recordatorio = EstadosRecordatorio.Pendiente;
        }

        public TurnoBE(ClienteBE pCliente, ServicioBE pServicio, EmpleadaBE pEmpleada, DateOnly pFecha, TimeOnly pHora)
        {
            this.Empleada = pEmpleada;
            this.Cliente = pCliente;
            this.Servicio = pServicio;
            this.Fecha = pFecha;
            this.Hora = pHora;
            this.Estado = 0;
            this.Recordatorio = EstadosRecordatorio.Pendiente;
        }

        public TurnoBE(object[] pItemArray, EmpleadaBE pEmpleada, ClienteBE pCliente, ServicioBE pServicio)
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Cliente = pCliente;
            this.Servicio = pServicio;
            this.NumeroTurno = Convert.ToString(pItemArray[3]);
            this.Fecha = DateOnly.FromDateTime(Convert.ToDateTime(pItemArray[4]));
            this.Hora = TimeOnly.Parse(pItemArray[5].ToString(), CultureInfo.InvariantCulture);
            this.Estado = Enum.Parse<EstadosTurno>(Convert.ToString(pItemArray[6]));
            this.Recordatorio = Enum.Parse<EstadosRecordatorio>(Convert.ToString(pItemArray[7]));
            this.Empleada = pEmpleada;
        }

        public enum EstadosTurno
        {
            Cancelado = -1, 
            Ausente = -2,
            Pendiente = 0,
            Realizado = 1,
            Cobrado = 2,
            Eliminado = 3
        }

        public enum EstadosRecordatorio
        {
            Enviado,
            Pendiente
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
