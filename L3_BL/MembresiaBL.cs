using L2_BE;
using L4_ORM;
using static GeneradoresDeNumero.GeneradoresDeNumero;

namespace L3_BL
{
    public class MembresiaBL
    {

        public MembresiaBL()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pMembresia"></param>
        /// <returns>Devuelve el ID de la membresía dada de alta</returns>
        public int Alta( MembresiaBE pMembresia)
        {
            pMembresia.Numero = GenerarNumeroMembresia();
            return MembresiaMA.Alta(pMembresia);
        }


        public void Renovar(MembresiaBE pMembresia)
        {
            if (pMembresia.Vencida)
                pMembresia.Vencimiento = DateOnly.FromDateTime(DateTime.Now.AddDays(30));
            else
                pMembresia.Vencimiento.AddDays(30);

            MembresiaMA.Renovar(pMembresia);
        }

        public void Finalizar(MembresiaBE pMembrecia)
        {
            pMembrecia.Vencimiento = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));
            MembresiaMA.Finalizar(pMembrecia);
        }

        public void ModificarPrecio(decimal pPrecio)
        {
            MembresiaMA.ModificarPrecio(pPrecio);
        }

        public List<MembresiaBE> ConsultarMembresias()
        {
            return MembresiaMA.ConsultarMembresias();
        }

        public decimal ConsultarValor()
        {
            return MembresiaMA.ConsultarValor();
        }
    }
}
