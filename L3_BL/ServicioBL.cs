using L2_BE;
using L4_ORM;
using static GeneradoresDeNumero.GeneradoresDeNumero;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_BL
{
    public class ServicioBL
    {

        public ServicioBL()
        {
        }

        public bool Alta(ServicioBE pServicio)
        {
            ServicioBE servicioExistente = ConsultarServicios().Find(s => s.Nombre == pServicio.Nombre);
            if (servicioExistente != null)
            {
                servicioExistente.Activo = true;
                servicioExistente.Descripcion = pServicio.Descripcion;
                servicioExistente.Precio = pServicio.Precio;

                ServicioMA.ModificarServicio(servicioExistente);
                return false;
            }

            pServicio.Numero = GenerarNumeroServicio();
            ServicioMA.AltaServicio(pServicio);
            return true;
        }

        public bool Baja(int pNumeroServicio)
        {
            return ServicioMA.BajaServicio(pNumeroServicio);
        }

        public int Modificar(ServicioBE pServicio)
        {
            return ServicioMA.ModificarServicio(pServicio);
        }

        public List<ServicioBE> ConsultarServicios()
        {
            return ServicioMA.ConsultarServicios();
        }

        public ServicioBE BuscarServicio(int pIdServicio)
        {
            return ServicioMA.BuscarServicio(pIdServicio);
        }


    }
}
