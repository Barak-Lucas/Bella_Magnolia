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
    public class EmpleadaBL
    {
        public EmpleadaBL()
        {
        }

        public bool Alta(EmpleadaBE pEmpleada)
        {
            try
            {

                EmpleadaBE empleadaExistente = EmpleadaMA.ConsultarEmpleadas().Find(c => c.DNI == pEmpleada.DNI);
                if (empleadaExistente != null && empleadaExistente.Activo)
                    throw new Exception("Ya existe una empleada activo con ese DNI.\r" +
                                        $"Empleada encontrada: {empleadaExistente}");

                if (empleadaExistente != null && !empleadaExistente.Activo)
                {
                    empleadaExistente.Activo = true;
                    EmpleadaMA.ModificarEmpleada(empleadaExistente);
                    return true;
                }
                else
                {
                    pEmpleada.Numero = GenerarNumeroEmpleada();
                    EmpleadaMA.AltaEmpleada(pEmpleada);
                    return false;
                }
            }
            catch (Exception) { throw; }
        }

        public bool Baja(int pEmpleadaID)
        {
            return EmpleadaMA.BajaEmpleada(pEmpleadaID);
        }

        public int Modificar(EmpleadaBE pEmpleada)
        {
            return EmpleadaMA.ModificarEmpleada(pEmpleada);
        }

        public List<EmpleadaBE> ConsultarEmpleadas()
        {
            return EmpleadaMA.ConsultarEmpleadas();
        }

        public EmpleadaBE BuscarEmpleada(int pEmpleadaID)
        {
            return EmpleadaMA.BuscarEmpleada(pEmpleadaID);
        }

    }
}
