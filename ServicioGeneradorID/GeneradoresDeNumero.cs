using L2_BE;
using L5_DAO;

namespace GeneradoresDeNumero
{
    public static class GeneradoresDeNumero
    {

        static DAO dao = new DAO();

        /// <summary>
        /// Genera el numero de cliente con el formato CLI-000001
        /// </summary>
        /// <returns>El numeor de cliente o NULL si hubo un error.</returns>
        /// 
        public static string? GenerarNumeroCliente()
        {
            try
            {

                object[] respuesta = dao.EjecutarQuery(@"BEGIN TRANSACTION;
                                                        UPDATE Contadores 
                                                        SET UltimoValor = UltimoValor + 1
                                                        OUTPUT INSERTED.UltimoValor
                                                        WHERE Nombre = 'Clientes';
                                                        COMMIT TRANSACTION;
                                                      ").First();

                //Como selecciono el campo específico, el numero está en el [0]
                int numero = Convert.ToInt32(respuesta[0]);
                return $"CLI-{numero:D6}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar numero de cliente.\rMensaje: {ex.Message}\rOrgen: {ex.Source}\rSeguimiento de pila: {ex.StackTrace}", ex);
            }
        }

        /// <summary>
        /// Genera el numero de empleada con el formato EMP-000001
        /// </summary>
        /// <returns>El numeor de empleada o NULL si hubo un error.</returns>
        /// 
        public static string? GenerarNumeroEmpleada()
        {
            try
            {

                object[] respuesta = dao.EjecutarQuery(@"BEGIN TRANSACTION;
                                                        UPDATE Contadores 
                                                        SET UltimoValor = UltimoValor + 1
                                                        OUTPUT INSERTED.UltimoValor
                                                        WHERE Nombre = 'Empleadas';
                                                        COMMIT TRANSACTION;
                                                      ").First();

                //Como selecciono el campo específico, el numero está en el [0]
                int numero = Convert.ToInt32(respuesta[0]);
                return $"EMP-{numero:D6}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar numero de empleada.\rMensaje: {ex.Message}\rOrgen: {ex.Source}\rSeguimiento de pila: {ex.StackTrace}", ex);
            }
        }

        /// <summary>
        /// Genera el numero de combo con el formato CMB-001
        /// </summary>
        /// <returns>El numeor de combo o NULL si hubo un error.</returns>
        /// 
        public static string? GenerarNumeroCombo()
        {
            try
            {

                object[] respuesta = dao.EjecutarQuery(@"BEGIN TRANSACTION;
                                                        UPDATE Contadores 
                                                        SET UltimoValor = UltimoValor + 1
                                                        OUTPUT INSERTED.UltimoValor
                                                        WHERE Nombre = 'Combos';
                                                        COMMIT TRANSACTION;
                                                      ").First();

                //Como selecciono el campo específico, el numero está en el [0]
                int numero = Convert.ToInt32(respuesta[0]);
                return $"CMB-{numero:D3}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar numero de combo.\rMensaje: {ex.Message}\rOrgen: {ex.Source}\rSeguimiento de pila: {ex.StackTrace}", ex);
            }
        }

        /// <summary>
        /// Genera el numero de cliente con el formato SER-001
        /// </summary>
        /// <returns>El numeor de cliente o NULL si hubo un error.</returns>
        /// 
        public static string? GenerarNumeroServicio()
        {
            try
            {

                object[] respuesta = dao.EjecutarQuery(@"BEGIN TRANSACTION;
                                                        UPDATE Contadores 
                                                        SET UltimoValor = UltimoValor + 1
                                                        OUTPUT INSERTED.UltimoValor
                                                        WHERE Nombre = 'Servicios';
                                                        COMMIT TRANSACTION;
                                                      ").First();

                //Como selecciono el campo específico, el numero está en el [0]
                int numero = Convert.ToInt32(respuesta[0]);
                return $"SER-{numero:D3}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar numero de servicio.\rMensaje: {ex.Message}\rOrgen: {ex.Source}\rSeguimiento de pila: {ex.StackTrace}", ex);
            }
        }

        public static string? GenerarNumeroTurno()
        {
            try
            {

                object[] respuesta = dao.EjecutarQuery(@"BEGIN TRANSACTION;
                                                        UPDATE Contadores 
                                                        SET UltimoValor = UltimoValor + 1
                                                        OUTPUT INSERTED.UltimoValor
                                                        WHERE Nombre = 'Turnos';
                                                        COMMIT TRANSACTION;
                                                      ").First();

                //Como selecciono el campo específico, el numero está en el [0]
                int numero = Convert.ToInt32(respuesta[0]);
                return $"TUR-{numero:D6}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar numero de turno.\rMensaje: {ex.Message}\rOrgen: {ex.Source}\rSeguimiento de pila: {ex.StackTrace}", ex);
            }
        }

        /// <summary>
        /// Genera el numero de factura con el formato FAC-000001
        /// </summary>
        /// <returns>El numero de factura o NULL si hubo un error.</returns>
        /// 
        public static string? GenerarNumeroFactura()
        {
            try
            {
                object[] respuesta = dao.EjecutarQuery(@"BEGIN TRANSACTION;
                                                        UPDATE Contadores 
                                                        SET UltimoValor = UltimoValor + 1
                                                        OUTPUT INSERTED.UltimoValor
                                                        WHERE Nombre = 'Facturas';
                                                        COMMIT TRANSACTION;
                                                      ").First();

                //Como selecciono el campo específico, el numero está en el [0]
                int numero = Convert.ToInt32(respuesta[0]);
                return $"FAC-{numero:D6}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar numero de factura.\rMensaje: {ex.Message}\rOrgen: {ex.Source}\rSeguimiento de pila: {ex.StackTrace}", ex);
            }
        }


        /// <summary>
        /// Genera el numero de membresia con el formato MEM-000001
        /// </summary>
        /// <returns>El numero de factura o NULL si hubo un error.</returns>
        /// 
        public static string? GenerarNumeroMembresia()
        {
            try
            {
                object[] respuesta = dao.EjecutarQuery(@"BEGIN TRANSACTION;
                                                        UPDATE Contadores 
                                                        SET UltimoValor = UltimoValor + 1
                                                        OUTPUT INSERTED.UltimoValor
                                                        WHERE Nombre = 'Membresia';
                                                        COMMIT TRANSACTION;
                                                      ").First();

                //Como selecciono el campo específico, el numero está en el [0]
                int numero = Convert.ToInt32(respuesta[0]);
                return $"MEM-{numero:D6}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar numero de membresia.\rMensaje: {ex.Message}\rOrgen: {ex.Source}\rSeguimiento de pila: {ex.StackTrace}", ex);
            }
        }
    }
}
