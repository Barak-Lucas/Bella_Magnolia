using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class MembresiaBE : Entidad
    {
        public string Numero { get; set; }

        public ClienteBE Cliente { get; set; }

        public DateOnly Vencimiento { get; set; }

        public bool Vencida
        {
            get 
            {
                return DiasRestantes < 0;
            }
        }

        public int DiasRestantes 
        {
            get
            {
                TimeSpan diferencia = Convert.ToDateTime(Vencimiento.ToString()) - DateTime.Now;
                return diferencia.Days;
            }         
        }

        public MembresiaBE()
        {

        }

        public MembresiaBE(ClienteBE pCliente)
        {
            this.Cliente = pCliente;
            this.Vencimiento = DateOnly.FromDateTime(DateTime.Now.AddDays(30));
        }

        public MembresiaBE(Object[] pItemArray, ClienteBE pCliente)
        {
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Cliente = pCliente;
            this.Numero = Convert.ToString(pItemArray[1]);
            this.Vencimiento = DateOnly.FromDateTime(Convert.ToDateTime(pItemArray[3]));
        }

        public override string ToString()
        {
            return Numero;
        }
    }
}
