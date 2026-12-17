using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos
{
    public static class ProgramasHelpers
    {
        public static decimal CalcularPorciento(decimal valor, decimal diferencia)
        {
            return  Math.Round((diferencia / valor) * 100,1);
        }
    }
}