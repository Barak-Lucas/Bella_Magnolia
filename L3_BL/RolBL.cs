using L2_BE;
using L4_ORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_BL
{
    public class RolBL
    {

        public RolBL()
        {

        }

        public void Alta(PermisoCompuestoBE pRol)
        {
            try
            {
                SistemaMA.AltaRol(pRol);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Baja(int pRolID)
        {
            try
            {
                SistemaMA.BajaPermiso(pRolID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Modificar(Permiso pRol)
        {
            try
            {
                SistemaMA.ModificarNombreRol(pRol);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public Permiso BuscarRol(int pRolID)
        {
            try
            {
                return SistemaMA.BuscarPermiso(pRolID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<PermisoCompuestoBE> ConsultarRoles()
        {
            try
            {
                return SistemaMA.ConsultarRoles();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<PermisoCompuestoBE> ConsultarRolesDelUsuario(int pUsuarioID)
        {
            try
            {
                return SistemaMA.ConsultarRolesUsuario(pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void AsociarPermisoAlRol(int pRolID, int pPermisoID)
        {
            try
            {
                SistemaMA.AsociarPermisoAlRol(pRolID, pPermisoID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void DesasociarPermisoDelrol(int pPermisoID, int pRolID)
        {
            try
            {
                SistemaMA.DesasignarPermisoAlRol(pPermisoID, pRolID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void AsociarRolAlUsuario(int pRolID, int pUsuarioID)
        {
            try
            {
                SistemaMA.AsociarPermisoAlUsuario(pRolID, pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void DesasociarRolDelUsuario(int pRolID, int pUsuarioID)
        {
            try
            {
                SistemaMA.DesasignarRolAUsuario(pRolID, pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<Permiso> ConsultarPermisosDeRol(int pRolID)
        {
            try
            {
                return SistemaMA.ConsultarPermisosDeRol(pRolID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<Permiso> ConsultarRolesYPermisosDelUsuario(int pUsuarioID)
        {
            try
            {
                return SistemaMA.ConsultarRolesYPermisosDelUsuario(pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
