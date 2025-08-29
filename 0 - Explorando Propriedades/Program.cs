using _0___Explorando_Propriedades.Models;
// Para usar outras informações regionalizadas é preciso iniciar o namespace que contem as especificações.
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using Newtonsoft.Json;

// Fragmento sobre deserialização de dados
string conteudoArquivo = File.ReadAllText("Arquivos/vendas.json");
//Aqui é o comando para localizar o arquivo e ler linha a linha todos os objetos.
List<Venda> listaVendaDeserializada = JsonConvert.DeserializeObject<List<Venda>>(conteudoArquivo);

// Necessario criar campo a campo cada dado que vier no json, criando campos individuais com o exato mesmo nome que o arquivo de origem
foreach (Venda venda in listaVendaDeserializada)
{
    // Esse Foreach é pra passar item a item do .json e imprimir os dados para deserializar o objeto!
    Console.WriteLine($"ID: {venda.ID}, Produto: {venda.Produto}, " +
                    $"Preço: {venda.Preco}, Data: {venda.DataVenda.ToString("dd/MM/yyyy HH:mm")} ");

}











// // Fragmento de estudo de Serialização em JSON
// DateTime dataAtual = DateTime.Now;

// List<Venda> listaVendas = new List<Venda>();


// Venda v1 = new Venda(1, "Material de Escritório", 25.00M, dataAtual);
// Venda v2 = new Venda(2, "Licença de Software", 210.00M, dataAtual); 

// listaVendas.Add(v1);
// listaVendas.Add(v2);

// string serializado = JsonConvert.SerializeObject(listaVendas, Formatting.Indented);

// File.WriteAllText("Arquivos/vendas.json", serializado);

// Console.WriteLine(serializado);





// // Estudo de If Ternário
// int numero = 10;
// bool numeroValido = false;

// // If Ternário
// numeroValido = (numero % 2) == 0;

// // (numeroValido ? "par" : "ímpar") o que isso quer dizer é Variável ? "Positivo" : "Negativo"
// // Ele é mais simples porém serve para casos onde existe SOMENTE UM IF e SOMENTE UM ELSE.
// Console.WriteLine($"O Número {numero} é" + (numeroValido ? "par" : "ímpar"));




// // Código com If Comum
// while (!numeroValido)
// {
//     Console.WriteLine("Digite um número: ");
//     string entrada = Console.ReadLine();


//     if (int.TryParse(entrada, out numero))
//     {
//         numeroValido = true;
//         if (numero % 2 == 0)
//         {
//             Console.WriteLine($"O número {numero} é par.");
//         }
//         else
//         {
//             Console.WriteLine($"O número {numero} é Ímpar");
//         }
//     }
//     else
//     {
//         Console.WriteLine("Entrada inválida! Digite um número inteiro válido.");
//     }

// }
// Console.WriteLine("Aperte qualquer tecla para encerrar.");
// Console.ReadKey();
// Environment.Exit(0);










// // Fragmento para estudo de desconstrutores
// Pessoa p1 = new Pessoa("Victor", "Arruda");

// (string nome, string sobrenome) = p1;

// Console.WriteLine($"{nome} {sobrenome}");







// //Fragmento para estudo de tuplas em métodos e descartes!
// LeituraArquivo arquivo = new LeituraArquivo();

// // quantidadeLinhas não declarado para estudar descarte de informação, caso fosse necessário basta substituir o _
// var (sucesso, linhasArquivo, _) = arquivo.LerArquivo("Arquivos/arquivoLeitura.txt");

// if (sucesso)
// {
//     //Informação a ser descartada!
//     //Console.WriteLine("Quantidade Linhas do Arquivo: " + quantidadeLinhas);

//     foreach (string linha in linhasArquivo)
//     {
//         Console.WriteLine(linha);

//     }
// }
// else
// {
//     Console.WriteLine("Não foi possível ler o arquivo");
// }








// // Fragmento para estudo de Tuplas (Variável com multiplos tipos de dados)
// (int, string, string, decimal) tuplaTeste = (1, "Victor", "Arruda", 1.83M);
// Console.WriteLine($"ID: {tuplaTeste.Item1}");
// Console.WriteLine($"Nome: {tuplaTeste.Item2}");
// Console.WriteLine($"Sobrenome: {tuplaTeste.Item3}");
// Console.WriteLine($"Altura: {tuplaTeste.Item4}");

// //Essa é a maneira mais recomendada!!!
// (int ID, string Nome, string Sobrenome, decimal Altura) tuplaDois = (2, "Thaynan", "Peroni", 1.62M);

// Console.WriteLine($"ID: {tuplaDois.ID}");
// Console.WriteLine($"Nome: {tuplaDois.Nome}");
// Console.WriteLine($"Sobrenome: {tuplaDois.Sobrenome}");
// Console.WriteLine($"Altura: {tuplaDois.Altura}");

// //Outras formas de representar uma tupla!
// //ValueTuple<int, string, string, decimal> outroExemploTuplaCreate = (3, "Teste", "Teste Sobrenome", 1.32M);
// //var outroExemploTuplaCreate = Tuple.Create(3, "Teste", "Teste Sobrenome", 1.32M);








// //Código para estudar Dictionary (ies)
// Dictionary<string, string> estados = new Dictionary<string, string>();

// estados.Add("SP", "São Paulo");
// estados.Add("BA", "Bahia");
// estados.Add("MG", "Minas Gerais");

// //Isso gera uma exceção pois elementos em um dictionary devem ter uma CHAVE unica, podem ter o mesmo valor
// //estados.Add("BA", "Bahia");

// // Por consequencia isso é possível pois a chave é diferente mesmo que o valor seja o mesmo.
// estados.Add("BA2", "Bahia");

// // foreach (KeyValuePair<string, string> item in estados) esse é o código por extenso
// // Tambem pode ser utilizado o argumento var faz o mesmo que o KeyValuePair
// foreach (var item in estados)
// {
//     Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
// }

// Console.WriteLine("-------------");

// // Remove funciona com base na CHAVE única.
// estados.Remove("BA2");

// estados["SP"] = "São Paulo - Valor Editado";

// foreach (var item in estados)
// {
//     Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
// }

// Console.WriteLine(estados["MG"]);


// // Parte do código para estudar validações de chave!
// string chave = "BA";
// Console.WriteLine($"Verificando o elemento: {chave}");

// if (estados.ContainsKey(chave))
// {
//     Console.WriteLine($"Chave Já existente! {chave}");
// }
// else
// {
//     Console.WriteLine($"É seguro adicionar a Chave {chave}!");
// }









// //Código para estudo de Pilhas, sempre funcionam em LIFO!
// Stack<int> pilha = new Stack<int>();

// pilha.Push(4);
// pilha.Push(8);
// pilha.Push(16);
// pilha.Push(32);

// foreach (int item in pilha)
// {
//     Console.WriteLine(item);
// }

// //Esse é o comando para remover o topo da pilha!
// //pilha.Pop();
// //Atenção: O comando é executado mesmo dentro de um writeline!
// Console.WriteLine($"Removendo o elemento do topo: {pilha.Pop()}");


// foreach (int item in pilha)
// {
//     Console.WriteLine(item);
// }


// //Código para estudar Filas! FIFO.
// Queue<int> fila = new Queue<int>();

// fila.Enqueue(2);
// fila.Enqueue(4);
// fila.Enqueue(6);
// fila.Enqueue(8);

// foreach (int item in fila)
// {
//     Console.WriteLine(item);
// }

// //Para remover itens da fila, sempre pega o PRIMEIRO elemento, sempre FIFO!
// //fila.Dequeue();

// Console.WriteLine($"Removendo o Elemento: {fila.Dequeue()}");
// fila.Enqueue(10);

// foreach (int item in fila)
// {
//     Console.WriteLine(item);

// }


// //Código para estudar throw exception em uma stack.
// new ExemploExcecao().Metodo1();

// //Código para estudar exceções genéricas e específicas.
// try
// {
//     //Endereço do arquivo .txt errado de propósito a fim de estudar exceções (correto sem _) - File Not Found
//     //string[] linhas = File.ReadAllLines("Arquivos/arquivo_Leitura.txt");

//     ////Endereço do arquivo .txt errado de propósito a fim de estudar exceções (correto sem o /pasta1/) - Directory Not Found
//     string[] linhas = File.ReadAllLines("Arquivos/pasta1/arquivoLeitura.txt");


//     foreach (string linha in linhas)
//     {
//         Console.WriteLine(linha);
//     }
// }
// catch (FileNotFoundException ex)
// {
//     Console.WriteLine($"Arquivo não encontrado. {ex.Message}");
// }

// catch (DirectoryNotFoundException ex)
// {
//     Console.WriteLine($"Pasta não encontrada. {ex.Message}");
// }

// catch (Exception ex)
// {
//     Console.WriteLine($"Ocorreu uma exceção genérica. {ex.Message}");
// }
// finally
// {
//     Console.WriteLine("Chegou até aqui!");
// }













// //Códigos relacionados a formatação de dados
// DateTime data = DateTime.Now;
// Console.WriteLine(data);

// Console.WriteLine(data.ToString("dddd dd/MM/yyyy HH:mm"));

// Console.WriteLine(data.ToShortDateString());
// Console.WriteLine(data.ToShortTimeString());

// DateTime data2 = DateTime.Parse("30/04/2022 18:00");
// Console.WriteLine(data2);

// // Assim também funciona porém não checa se a data é valida e crasha o programa se não for
// string dataString = "2022-04-17 18:00";
// DateTime data3 = DateTime.Parse(dataString);

// Console.WriteLine(data3);


// bool sucesso = DateTime.TryParseExact( dataString, //variável a ser convertida
//                         "yyyy-MM-dd HH:mm", // formato da data em questão
//                         CultureInfo.InvariantCulture, DateTimeStyles.None, // informações de cultura e estilo
//                         out DateTime data4); //variável que vai ser armazenada a conversão

// if (sucesso)
// {
//     Console.WriteLine($"Conversão com sucesso! Data: {data4}");

// }
// else
// {
//     Console.WriteLine($"{dataString} é um Formato de data inválida!");
// }
//     Console.WriteLine(data4);




// //Esse é um código teste para analisar as diferentes formatações.
// //Essa linha inicializa a "Cultura" e aplica TUDO de outra região de acordo com o solicitador no parâmetro.
// CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("jp-JP");

// decimal valorMonetario = 1582.40M;

// // esse :C é para formatar a variavel anterior em "Currency" puxando as especificações do sistema.
// //Console.WriteLine($"{valorMonetario:C}");

// // Dessa maneira ele modifica a cultura somente dentro do writeline, mesmo o sistema estando em outra cultura.
// Console.WriteLine(valorMonetario.ToString("C", CultureInfo.CreateSpecificCulture("en-US")));

// // Ao modificar o parâmetro C ele aumenta ou diminui casas decimais do resultado apresentado (0 é nada, 1 é 1 casa decimal e assim vai).
// Console.WriteLine(valorMonetario.ToString("C0", CultureInfo.CreateSpecificCulture("en-US")));

// double porcentagem = .3421;

// Console.WriteLine(porcentagem.ToString("P"));

// int numero = 1234567;
// // Também é possível personalizar como o valor vai ser apresentado.
// Console.WriteLine(numero.ToString("##-##-##"));





// //Esse é o código para utilizar o Curso e Pessoa!
// //New Pessoa é uma Instância da classe, podemos ter quantas quiser.
// Pessoa p1 = new Pessoa("Victor", "Arruda");

// // p1.Nome = "Victor";
// // p1.Sobrenome = "Arruda";

// //Os parâmetros podem ser informados já referenciando em que os valores de nome e sobrenome são atribuidos.
// Pessoa p2 = new Pessoa(nome: "Thaynan",sobrenome: "Peroni");
// // Essa forma de instanciar é "manual" a forma mais eficiente seria com o construtor pessoa usado acima.
// // p2.Nome = "Thaynan";
// // p2.Sobrenome = "Peroni";

// Curso cursoDeIngles = new Curso();
// cursoDeIngles.Nome = "Ingles";
// cursoDeIngles.Alunos = new List<Pessoa>();

// cursoDeIngles.AdicionarAluno(p1);
// cursoDeIngles.AdicionarAluno(p2);
// cursoDeIngles.ListarAluno();


// Pessoa p1 = new Pessoa();

// p1.Nome = "Victor";
// p1.Sobrenome = "Arruda";
// // p1.NomeCompleto = "Teste"; //Não funciona pois a variável é somente leitura (Somente tem um GET não tem um SET).
// p1.Idade = 34;

// p1.Apresentar();


