using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace L2_BE
{
    public class BitacoraBE : Entidad
    {

        public DateOnly Fecha { get; set; }

        public TimeOnly Hora { get; set; }

        public Entrada Operacion { get; set; }

        public UsuarioBE Autor { get; set; }


        public BitacoraBE(DateOnly pFecha, TimeOnly pHora,  Entrada pOperacion, UsuarioBE pUsuario) 
        {
            this.Fecha = pFecha;
            this.Hora = pHora;
            this.Operacion = pOperacion;
            this.Autor = pUsuario;
            
        }

        public BitacoraBE(object[] pItemArray, UsuarioBE pUsuario) 
        {
            this.Autor = pUsuario;
            this.ID = Convert.ToInt32(pItemArray[0]);
            this.Operacion = Enum.Parse<Entrada>(Convert.ToString(pItemArray[1]));
            this.Fecha = DateOnly.FromDateTime(Convert.ToDateTime(pItemArray[3]));
            this.Hora = TimeOnly.Parse(pItemArray[4].ToString(), CultureInfo.InvariantCulture);
        }

        public enum Entrada
        {
            Backup,
            Restore
        }

    }
}
