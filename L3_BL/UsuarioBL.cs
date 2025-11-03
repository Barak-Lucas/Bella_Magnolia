using L2_BE;
using L4_ORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ServicioDeEncriptado.Encriptador;

namespace L3_BL
{
    public class UsuarioBL
    {

       
        public UsuarioBL()
        {

        }

        public void Alta(UsuarioBE pUsuario)
        {
            try
            {
                SistemaMA.AltaUsuario(pUsuario);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Baja(int pUsuarioID)
        {
            try
            {
                SistemaMA.BajaUsuario(pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Reactivar(int pUsuarioID)
        {
            try
            {
                SistemaMA.ReactivarUsuario(pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void Modificar(UsuarioBE pUsuario)
        {
            try
            {
                SistemaMA.ModificarUsuario(pUsuario);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public UsuarioBE? BuscarUsuario(int pUsuarioID)
        {
            try
            {
                List<UsuarioBE> usuarios = SistemaMA.ConsultarUsuarios();
                if (usuarios.Count == 0)
                {
                    return null;
                }
                return usuarios.Find(u => u.ID == pUsuarioID);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public UsuarioBE? BuscarUsuario(string pNombreUsuario)
        {
            try
            {
                List<UsuarioBE> usuarios = SistemaMA.ConsultarUsuarios();
                if (usuarios.Count == 0)
                {
                    return null;
                }
                return usuarios.Find(u => u.Nombre.ToLower() == pNombreUsuario.ToLower());
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void DesbloquearUsuario(UsuarioBE pUsuario)
        {
            try
            {
                pUsuario.Bloqueado = false;
                pUsuario.IntentosFallidos = 0;
                SistemaMA.ActualizarIntentosFallidos(pUsuario);
                SistemaMA.BloquearDesbloquearUsuario(pUsuario);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void BloquearUsuario(UsuarioBE pUsuario)
        {
            try
            {
                pUsuario.Bloqueado = true;
                SistemaMA.BloquearDesbloquearUsuario(pUsuario);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<UsuarioBE> ConsultarUsuarios()
        {
            try
            {
                return SistemaMA.ConsultarUsuarios();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public bool Login(UsuarioBE pUsuario, string pContraseña)
        {
            byte[] contraseñaByte = SistemaMA.ObtenerContraseñaUsuario(pUsuario.ID);

            string contraseña = Desencriptar(contraseñaByte, SistemaMA.key, SistemaMA.iv);
            if ( contraseña != pContraseña)
            {
                //Si tiene menos de 3 intentos fallidos sumar
                if (pUsuario.IntentosFallidos < 3)
                {
                    pUsuario.IntentosFallidos++;
                    SistemaMA.ActualizarIntentosFallidos(pUsuario);
                }
                else //si tiene más, intentosfallidos reset y bloquear
                {
                    pUsuario.Bloqueado = true;
                    SistemaMA.ActualizarIntentosFallidos(pUsuario);
                    BloquearUsuario(pUsuario);
                }
                return false;
            }
            if(pUsuario.IntentosFallidos > 0) //si ingresó bien la contraseña y tenía intentos fallidos sumados, modificarlo
            {
                pUsuario.IntentosFallidos = 0;
                SistemaMA.ActualizarIntentosFallidos(pUsuario);
            }
            return true; 
        }

        public string GetContraseña(int pUsuarioID)
        {
            byte[] contraseñaByte = SistemaMA.ObtenerContraseñaUsuario(pUsuarioID);
            return Desencriptar(contraseñaByte, SistemaMA.key, SistemaMA.iv);
        }
    }
}

