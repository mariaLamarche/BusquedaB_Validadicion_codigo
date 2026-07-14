using BusquedaB_Validadicion_codigo.Interfaces;
using BusquedaB_Validadicion_codigo.Modelos;


namespace BusquedaB_Validadicion_codigo.Services
{
    public class SearchCodigoService : ISearchCodigo
    {
        public bool ValidarCodigoDescuento(CodigoDescuento[] codigos, int codigoBuscado)
        {
            if (codigos == null || codigos.Length == 0)
                return false;
            int left = 0;
            int right = codigos.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (codigos[mid] == null)
                    return false;
                if (codigos[mid].Codigo == codigoBuscado)
                {
                    return true;
                }
                if (codigos[mid].Codigo < codigoBuscado)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return false;
        }
    }
}
