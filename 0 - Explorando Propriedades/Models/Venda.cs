using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// Linha para utilizar o Newtonsoft
using Newtonsoft.Json;

namespace _0___Explorando_Propriedades.Models
{
    public class Venda
    {
        public Venda(int id, string produto, decimal preco, DateTime dataVenda)
        {
            ID = id;
            Produto = produto;
            Preco = preco;
            // Vai sair em ISO 8601 - ISO das datas em independentes sistemas
            DataVenda = dataVenda;

        }
        public int ID { get; set; }

        // Caso algum campo venha diferente é possíovel adaptar a propriedade mesmo que fora das convensões da linguagem usada.
        // No caso abaixo seria no exemplo de um arquivo vir como nome_Produto e em seguida é pra ele ser atribuido somente a Produto.
        // [JsonProperty("nome_Produto")] 
        public string Produto { get; set; }
        public decimal Preco { get; set; }
        public DateTime DataVenda { get; set; }
    }
}