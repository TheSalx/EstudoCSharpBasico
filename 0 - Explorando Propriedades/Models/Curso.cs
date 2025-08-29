using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _0___Explorando_Propriedades.Models
{
    public class Curso
    {
        public string Nome { get; set; }
        public List<Pessoa> Alunos { get; set; } = new List<Pessoa>();

        public void AdicionarAluno(Pessoa aluno)
        {
            Alunos.Add(aluno);
        }

        public string ObterQuantidadeDeAlunosMatriculados()
        {
            int quantidade = Alunos.Count;
            return $"Quantidade de Alunos é {quantidade}";
        }

        public bool RemoverAluno(Pessoa aluno)
        {
            //Remove retorna um booleano, então dá pra "Aproveitar" o resultado dele direto para o return do método.
            return Alunos.Remove(aluno);

        }

        public void ListarAluno()
        {
            Console.WriteLine($"Alunos do curso de: {Nome}");

            
            for (int count = 0; count < Alunos.Count; count++)
            {
                // //Dessa forma é possivel modificar o texto retornado usando concatenação de strings.
                // int exibicao = count + 1;
                // string texto = "Nº " + exibicao + " - " + Alunos[count].NomeCompleto;

                // Essa é a forma de modificar o texto usando interpolação de string, denotado pelo símbolo de $ vindo a frente.
                // utilizando interpolação é possível alterar as variáveis direto na mesma linha, sem necessidade de criar uma nova variavel como
                // no exemplo anterior.
                string texto = $"Nº {count + 1} - {Alunos[count].NomeCompleto}";
                Console.WriteLine(texto);
            }
            
            //No caso de querer contar e numerar os alunos o foreach não é recomendado ou necessitara de mais implementações;
                // foreach (Pessoa aluno in Alunos)
                // {
                //     Console.WriteLine(aluno.NomeCompleto);
                // }
        }
    }
}