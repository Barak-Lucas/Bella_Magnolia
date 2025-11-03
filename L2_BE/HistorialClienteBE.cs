using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class HistorialClienteBE : Entidad
    {
        public ClienteBE Cliente { get; set; }

        public ServicioBE Servicio { get; set; }

        public bool Asistencia { get; set; }

        public HistorialClienteBE(ClienteBE pCliente, ServicioBE pServicio)
        {
            
        }
    }
}
