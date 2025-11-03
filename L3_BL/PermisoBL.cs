using L2_BE;
using L4_ORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_BL
{
    public class PermisoBL
    {


        public PermisoBL()
        {

        }

        //public void Alta(PermisoCompuestoBE pPermiso)
        //{
        //    try
        //    {
        //        SistemaMA.AltaPermiso(pPermiso);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        public void Baja(int pPermisoID)
        {
            try
            {
                SistemaMA.BajaPermiso(pPermisoID);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Permiso BuscarPermiso(int pPermisoID)
        {
            try
            {
                return SistemaMA.BuscarPermiso(pPermisoID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<PermisoCompuestoBE> ConsultarPermisos()
        {
            try
            {
                return SistemaMA.ConsultarPermisosYpermisosMenu();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void AsociarPermisoAlUsuario(int pPermisoID, int pUsuarioID)
        {
            try
            {
                SistemaMA.AsociarPermisoAlUsuario(pPermisoID, pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void DesasociarPermisoDelUsuario(int pPermisoID, int pUsuarioID)
        {
            try
            {
                SistemaMA.DesasignarPermisoAlUsuario(pPermisoID, pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}

