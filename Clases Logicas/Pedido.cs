using System;
using System.Collections.Generic;
using System.Text;

namespace Clases_Logicas
{
    public class Pedido
    {
        public int IdPedido { get; set; }
        public DateTime FechaPedido { get; set; }
        public decimal Total { get; set; }
        public string NombreEstado { get; set; }
    }
}
