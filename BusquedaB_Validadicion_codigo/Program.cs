using BusquedaB_Validadicion_codigo.Modelos;
using BusquedaB_Validadicion_codigo.Services;
using System;


namespace BusquedaB_Validadicion_codigo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el código de descuento que desea validar:");
            int codigoBuscado = Convert.ToInt32(Console.ReadLine());

            CodigoDescuento codigo = new CodigoDescuento { Codigo = codigoBuscado };

            bool codigoValido = MostrarCodigo(codigo, codigoBuscado);

            if (codigoValido)
            {
                Console.WriteLine($"El código {codigoBuscado} es válido. El descuento puede aplicarse.");
            }
            else
            {
                Console.WriteLine($"El código {codigoBuscado} no existe.");
            }

            Console.ReadKey();
        }


        static bool MostrarCodigo(CodigoDescuento codigo, int codigoBuscado)
        {
            CodigoDescuento[] codigos =
            {
            new CodigoDescuento { Codigo = 500 },
            new CodigoDescuento { Codigo = 100 },
            new CodigoDescuento { Codigo = 300 },
            new CodigoDescuento { Codigo = 200 },
            new CodigoDescuento { Codigo = 400 }
        };

            // Ordenar antes de usar búsqueda binaria
            OrdenarCodigos(codigos);

            SearchCodigoService searchCodigoService = new SearchCodigoService();

            bool encontrado = searchCodigoService.ValidarCodigoDescuento(codigos, codigoBuscado);

            return encontrado;
        }


        static void OrdenarCodigos(CodigoDescuento[] codigos)
        {
            for (int i = 0; i < codigos.Length - 1; i++)
            {
                for (int j = 0; j < codigos.Length - i - 1; j++)
                {
                    if (codigos[j].Codigo > codigos[j + 1].Codigo)
                    {
                        CodigoDescuento temporal = codigos[j];
                        codigos[j] = codigos[j + 1];
                        codigos[j + 1] = temporal;
                    }
                }
            }
        }
    }
}
