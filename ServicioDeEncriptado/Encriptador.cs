using System.Text;
using System.Security.Cryptography;
namespace ServicioDeEncriptado
{
    public class Encriptador
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pContraseña">La contraseña xd </param>
        /// <param name="pLlave">Permite que se pueda desencriptar la contraseña. Sin la llave, cagaste</param>
        /// <param name="pVectorInicializador">Permite que una misma contraseña no se encripte de la misma manera.</param>
        /// <returns></returns>
        public static byte[] Encriptar(string pContraseña, byte[] pLlave, byte[] pVectorInicializador)
        {
            try
            {
                byte[] textoCifrado;
                using (Aes aes = Aes.Create())
                {
                    ICryptoTransform encroptador = aes.CreateEncryptor(pLlave, pVectorInicializador);

                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encroptador, CryptoStreamMode.Write))
                        {
                            using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
                            {
                                streamWriter.Write(pContraseña);
                            }

                            textoCifrado = memoryStream.ToArray();
                        }

                    }
                }

                return textoCifrado;

            }
            catch (Exception) { throw; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pContraseña">La contraseña encriptada xd </param>
        /// <param name="pLlave">Permite que se pueda desencriptar la contraseña. Sin la llave, cagaste</param>
        /// <param name="pVectorInicializador">Permite que una misma contraseña no se encripte de la misma manera dos veces.</param>
        /// <returns></returns>
        public static string Desencriptar(byte[] pContraseñaCifrada, byte[] pLlave, byte[] pVectorInicializador)
        {
            try
            {
                string contraseñaDesencriptada = string.Empty;
                using (Aes aes = Aes.Create())
                {
                    ICryptoTransform desencriptador = aes.CreateDecryptor(pLlave, pVectorInicializador);

                    using (MemoryStream memoryStream = new MemoryStream(pContraseñaCifrada))
                    {
                        using (CryptoStream cryptoStream = new CryptoStream(memoryStream, desencriptador, CryptoStreamMode.Read))
                        {
                            using (StreamReader streamReader = new StreamReader(cryptoStream))
                            {
                                contraseñaDesencriptada = streamReader.ReadToEnd();
                            }
                        }
                    }
                }

                return contraseñaDesencriptada;
            }
            catch (Exception) { throw; }
        }
    }
}
