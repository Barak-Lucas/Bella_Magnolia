using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L2_BE;
using L4_ORM;

namespace L3_BL
{
    public class BitacoraBL
    {

        public BitacoraBL()
        {
        }

        public void CrearBackup(UsuarioBE pUsuario)
        {
            SistemaMA.CrearBackup(pUsuario);

        }

        public List<BitacoraBE> GetEntradasBitacoraBackups()
        {
            return SistemaMA.GetEntradasBitacora().Where(e => e.Operacion == BitacoraBE.Entrada.Backup).ToList();
        }

        public List<BitacoraBE> GetEntradasBitacora()
        {
            return SistemaMA.GetEntradasBitacora();
        }

        public string[] GetBackuspsDisponibles()
        {
            return SistemaMA.GetBackupsDisponibles();
        }

        public void Restore(UsuarioBE pUsuario, string pRutaBackup)
        {
            SistemaMA.Restore(pUsuario, pRutaBackup);
        }
    }
}
