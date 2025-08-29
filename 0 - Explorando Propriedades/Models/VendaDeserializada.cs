using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _0___Explorando_Propriedades.Models
{
    public class VendaDeserializada
    {
        public int ID { get; set; }
        public string Produto { get; set; }
        public decimal Preco { get; set; }
        public DateTime DataVenda { get; set; }
    }
}