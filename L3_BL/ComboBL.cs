using L4_ORM;
using L2_BE;
using static GeneradoresDeNumero.GeneradoresDeNumero;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_BL
{
    public class ComboBL
    {
        public ComboBL()
        {

        }

        public void Alta(ComboBE pCombo)
        {
            pCombo.Numero = GenerarNumeroCombo();
            ComboMA.Alta(pCombo);
        }

        public void Baja(int pIdCombo)
        {
            ComboMA.Baja(pIdCombo);
        }

        public void Modificar(ComboBE pCombo)
        {
            ComboMA.Modificar(pCombo);
        }

        public List<ComboBE> ConsultarCombos()
        {
            return ComboMA.ConsultarCombos().Where(c => c.Activo).ToList();
        }

        public int ClientesConComboVinculado(int idCombo)
        {
            return ComboMA.ClientesConComboVinculado(idCombo);
        }

        public ComboBE BuscarComboCliente(int pIdCliente)
        {
            return ComboMA.BuscarComboCliente(pIdCliente);
        }

        public void AsignarComboCliente(ComboBE comboSeleccionado, ClienteBE clienteCombo)
        {
            ComboMA.AsignarComboCliente(comboSeleccionado, clienteCombo);
        }

        public void DesvincularComboCliente(ClienteBE? clienteSeleccioando)
        {
            ComboMA.DesvincularComboCliente(clienteSeleccioando);
        }

        public ComboBE ConsultarComboCliente(ClienteBE clienteSeleccionado)
        {
            return ComboMA.BuscarComboCliente(clienteSeleccionado.ID);
        }

        public int ConsumirCombo(List<ServicioBE> serviciosConsumir, ComboBE comboClienteSeleccionado, ClienteBE cliente)
        {
            List<int> idServiciosConsumir = serviciosConsumir.Select(x => x.ID).ToList();
            int comboID = comboClienteSeleccionado.ID;
            int clienteID = cliente.ID;

            return ComboMA.ConsumirCombo(idServiciosConsumir, comboID, clienteID);
        }

        public void ResetConsumos(MembresiaBE membresia, ComboBE combo)
        {
            if (membresia.Vencida)
                throw new Exception("Membresía vencida en MembresiaBL.ResetConsumos()");
            ComboMA.ResetConsumos(membresia, combo);
        }
    }
}
