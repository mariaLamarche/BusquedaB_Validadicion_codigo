using BusquedaB_Validadicion_codigo.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusquedaB_Validadicion_codigo.Interfaces
{
    public interface ISearchCodigo
    {
        bool ValidarCodigoDescuento(CodigoDescuento[] codigos, int codigoBuscado);
    }
}
