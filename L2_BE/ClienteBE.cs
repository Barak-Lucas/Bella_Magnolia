using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_BE
{
    public class ClienteBE : PersonaBE
    {
        public string? Numero { get; set; }

        public bool VIP { get; set; }

        /// <summary>
        /// Esta propiedad es una muestra de mi vagancia. Por no querer hacerlo diréctamente al momento de actualizar los turnos
        /// en la base de datos ahora que casi termino el proyecto
        /// decido pegarle un tiro en la pierna a mi futuro yo y calcularlo en un método específico cada vez que se necesite calcular 
        /// esta propiedad.
        /// </summary>
        public decimal Asistencia { get; set; }

        /// <summary>
        /// Esta propiedad es una muestra de mi vagancia. Por no querer hacerlo diréctamente al momento de actualizar los turnos
        /// en la base de datos ahora que casi termino el proyecto
        /// decido pegarle un tiro en la pierna a mi futuro yo y calcularlo en un método específico cada vez que se necesite calcular 
        /// esta propiedad.
        /// </summary>
        public int Servicios { get; set; }



        public ClienteBE()
        {

        }

        public ClienteBE( string pNombre, string pApellido, int pDNI, string pWhatsApp, DateOnly pNacimiento)
        {
            this.Nombre = pNombre;
            this.Apellido = pApellido;
            this.DNI = pDNI;
            this.WhatsApp = pWhatsApp;
            this.Nacimiento = pNacimiento;
            this.Activo = true;
            this.VIP = false;
        }

        public ClienteBE(string pNumCliente, string pNombre, string pApellido, int pDNI, string pWhatsApp , DateOnly pNacimiento)
        {
            this.Numero = pNumCliente;
            this.Nombre = pNombre;
            this.Apellido = pApellido;
            this.DNI = pDNI;
            this.WhatsApp = pWhatsApp;
            this.Nacimiento = pNacimiento;
            this.Activo = true;
            this.VIP = false;
        }

        public ClienteBE(object[] pItemArray) 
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
                throw new Exception($"Error al instanciar el objeto Cliente. Falló la conversión de campos en el constructor\r{ex.Message}", ex);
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
