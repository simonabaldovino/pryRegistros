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
        static public void precarga()
        {
            Clientes[IND].Codigo = 10;
            Clientes[IND].Nombre = "Ana";
            Clientes[IND].Deuda = 1000;
            Clientes[IND].Limite = 10000;
            IND++;
            Clientes[IND].Codigo = 20;
            Clientes[IND].Nombre = "Diego";
            Clientes[IND].Deuda = 0;
            Clientes[IND].Limite = 20000;
            IND++;
            Clientes[IND].Codigo = 30;
            Clientes[IND].Nombre = "María";
            Clientes[IND].Deuda = 3000;
            Clientes[IND].Limite = 30000;
            IND++;
        }

        static public void OrdenarPorCodigoAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                if (Clientes[i].Codigo > Clientes[i + 1].Codigo)
                {
                    Aux = Clientes[i];
                    Clientes[i] = Clientes[i + 1];
                    Clientes[i + 1] = Aux;
                }
                i++;
                }
                c++;
            }
        }
        static public void OrdenarPorCodigoDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                    if (Clientes[i].Codigo < Clientes[i + 1].Codigo)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorNombreAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                    if (Clientes[i].Nombre.CompareTo(Clientes[i + 1].Nombre) > 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorNombreDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                    if (Clientes[i].Nombre.CompareTo(Clientes[i + 1].Nombre) < 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorLimiteAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                    if (Clientes[i].Limite > Clientes[i + 1].Limite)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorLimiteDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                    if (Clientes[i].Limite < Clientes[i + 1].Limite)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorDeudaDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                    if (Clientes[i].Deuda < Clientes[i + 1].Deuda)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }
        static public void OrdenarPorDeudaAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {
                    if (Clientes[i].Deuda > Clientes[i + 1].Deuda)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }
    }
}
