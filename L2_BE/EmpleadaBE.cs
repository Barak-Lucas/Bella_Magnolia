using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class EmpleadaBE : PersonaBE
    {
        public string? Numero { get; set; }

        public EmpleadaBE()
        {

        }

        public EmpleadaBE(string pNombre, string pApellido, int pDNI, string pWhatsApp, DateOnly pNacimiento)
        {
            this.Nombre = pNombre;
            this.Apellido = pApellido;
            this.DNI = pDNI;
            this.WhatsApp = pWhatsApp;
            this.Nacimiento = pNacimiento;
            this.Activo = true;
        }

        public EmpleadaBE(string pNumCliente, string pNombre, string pApellido, int pDNI, string pWhatsApp, DateOnly pNacimiento)
        {
            this.Numero = pNumCliente;
            this.Nombre = pNombre;
            this.Apellido = pApellido;
            this.DNI = pDNI;
            this.WhatsApp = pWhatsApp;
            this.Nacimiento = pNacimiento;
            this.Activo = true;
        }

        public EmpleadaBE(object[] pItemArray)
        {
            try
            {
                this.ID = Convert.ToInt32(pItemArray[0]);
                this.Numero = Convert.ToString(pItemArray[1]);
                this.Nombre = Convert.ToString(pItemArray[2]);
                this.Apellido = Convert.ToString(pItemArray[3]);
                this.DNI = Convert.ToInt32(pItemArray[4]);
                this.WhatsApp = Convert.ToString(pItemArray[5]);
                this.Nacimiento = DateOnly.FromDateTime(Convert.ToDateTime(pItemArray[6]));
                this.Activo = Convert.ToBoolean(pItemArray[7]);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al instanciar el objeto Empleada. Falló la conversión de campos en el constructor\r{ex.Message}", ex);
            }

        }

        /// <summary>
        /// Devuelve Nombre Apellido
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{this.Nombre} {this.Apellido}";
        }

        /// <summary>
        /// Devuelve [NumeroCliente] - nombre  apellido
        /// </summary>
        /// <returns></returns>
        public string Identidad()
        {
            return $"[{this.Numero}] - {this.Nombre} {this.Apellido}";
        }
    }
}
