using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _0___Explorando_Propriedades.Models
{
    public class Pessoa
    {
        public Pessoa()
        {

        }


        public Pessoa(string nome, string sobrenome)
        {
            Nome = nome;
            Sobrenome = sobrenome;
        }

        public void Deconstruct(out string nome, out string sobrenome)
        {
            nome = Nome;
            sobrenome = Sobrenome;
        }


        //Criação de um campo _nome para poder encapsular dados do nome para criar validações.
        private string _nome;
        private int _idade;

        public string Nome
        {
            //Quando o código tem uma condição só, é melhor usar o Body Expression "=>" para simplificar
            get => _nome.ToUpper();
            //Caso tenha mais de uma condição o get pode ser "Aberto" em mais linhas
            // {
            //     return _nome.ToUpper();
            // }

            // Set tambem pode usar Body Expression "set => _nome = value;" porém não teria como fazer um ArgumentException nesse caso.
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("O nome não pode ser vazio");
                }

                _nome = value;
            }
        }
        public string Sobrenome
        {
            get; set;
        }

        public string NomeCompleto => $"{Nome} {Sobrenome}".ToUpper();
        
        public int Idade
        {
            get => _idade;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("A idade não pode ser menor que zero");
                }

                _idade = value;
            }


        }

        public void Apresentar()
        {
            Console.WriteLine($"Nome: {NomeCompleto}, Idade: {Idade}");

        }
    }
}