using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class PersonaBE : Entidad
    {
        public virtual string? Nombre { get; set; }

        public virtual string? Apellido { get; set; }

        public virtual int DNI { get; set; }

        public virtual string? WhatsApp { get; set; }

        public virtual bool Activo { get; set; }

        public virtual DateOnly? Nacimiento { get; set; }
    }
}
