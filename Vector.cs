using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryRegistros
{
    internal class Vector
    {
        public struct RegCli
        {
            public Int32 Codigo;
            public String Nombre;
            public Decimal Deuda;
            public Decimal Limite;
        };

        static public RegCli[] Clientes  = new RegCli[10];

        static public Int32 IND = 0;
    }
}
