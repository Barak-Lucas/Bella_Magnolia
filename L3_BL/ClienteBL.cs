using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L2_BE;
using L4_ORM;
using static GeneradoresDeNumero.GeneradoresDeNumero;

namespace L3_BL
{
    public class ClienteBL
    {


        public ClienteBL()
        {

        }

        public bool Alta(ClienteBE pCliente)
        {
            try
            {
               
                ClienteBE clienteExistente = ClienteMA.ConsultarClientes().Find(c => c.DNI == pCliente.DNI);
                if (clienteExistente != null && clienteExistente.Activo)
                    throw new Exception("Ya existe un cliente activo con ese DNI.\r" +
                                        $"Cliente encontrado: {clienteExistente}");

                if (clienteExistente != null && !clienteExistente.Activo)
                {
                    clienteExistente.Activo = true;
                    ClienteMA.ModificarCliente(clienteExistente);
                    return true;
                }
                else
                {
                    pCliente.Numero = GenerarNumeroCliente();
                    ClienteMA.AltaCliente(pCliente);
                    return false;
                }
            }
            catch (Exception) { throw; }
        }

        public bool Baja(int pNumeroCliente)
        {
            return ClienteMA.BajaCliente(pNumeroCliente);
        }

        public int Modificar(ClienteBE pCliente)
        {
            return ClienteMA.ModificarCliente(pCliente);
        }

        public List<ClienteBE> ConsultarClientes()
        {
            List<ClienteBE> listaReturn = ClienteMA.ConsultarClientes();

            return listaReturn;

        }

        public ClienteBE BuscarCliente(int pIdCliente)
        {

            return ConsultarClientes().Find(c => c.ID == pIdCliente);
        }
        public ClienteBE BuscarCliente(string pNumeroCliente)
        {
            return ConsultarClientes().Find(c => c.Numero == pNumeroCliente);
        }


    }
}
