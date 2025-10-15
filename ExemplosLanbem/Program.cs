using static System.Console;
using static System.Convert;
/*
List<string> pessoas = new List<string>();  
pessoas.Add("Ana Vasconselo");
pessoas.Add("Bia soares");
pessoas.Add("Carlos sousa");
pessoas.Add("Daniel tifu");
pessoas.Add("Rafael sousa");
pessoas.Add("Gui braga");

WriteLine("############# FILTRO DE NOMES #############");
WriteLine();

// FILTRANDO OS NOMES
// COMANDO PARA COMSUTAR UM NOME 
var nomePesquisar = pessoas.Where(p => p == "Carlos sousa").FirstOrDefault();


WriteLine(nomePesquisar);

WriteLine("########## NOMES FILTRADOS #############");
WriteLine();
Write("Nomes para filtrar:  ");
var nomepes = ReadLine();
var nomesFiltrados = pessoas.Where(p => p.Contains(nomepes)).ToList();

//var nomesFiltrados = pessoas.Where(p => p.Contains("sousa")).ToList();

foreach (var nome in nomesFiltrados)
{
    WriteLine("NOME " + nome);
}


WriteLine("###################### NOMES EM ORDEM ALFABETICA ###############");
WriteLine();

var nomesOrdemAlfabetica = pessoas.OrderBy(o => o).ToList();

foreach (var nome in nomesOrdemAlfabetica)
{
    WriteLine("NOME " + nome);
}
*/


List<double> valores = new List<double>();

int cont = 0;
Random random = new Random();
while(cont < 500)
{
   double valor = random.Next(1, 500000);
    valores.Add(valor);
    cont++;
}
// quantos valore acimas de 3000
double qtdValor1 = valores.Where(v => v >3000).Count();
double total = valores.Count();

WriteLine("Valore acima de 3000:" + qtdValor1);
var percentual = (qtdValor1 / valores.Count());
WriteLine("Qual é a porcentagem acima de 3000: " + percentual.ToString("P"));



double soma = valores.Sum(x => x);
WriteLine("Total valor:  " + soma);

double media = valores.Sum(x => x);
WriteLine("Media dos valores:  " + media);

double maior = valores.Sum(x => x);
WriteLine("maior valor da Lista:  " + maior);

double menor = valores.Sum(x => x);
WriteLine("Menor valor da Lista:  " + menor);


var valoresOrdemDecresente = valores.OrderByDescending(v => v).ToList();

foreach (var valor in valoresOrdemDecresente)
{
    WriteLine("VALOR: " + valor);

}
WriteLine("#######################################################################");
var valoresCrescente = valores.OrderBy(v => 50000).ToList();

foreach (var valor in valoresCrescente)
{
    WriteLine("VALOR: " + valor);

}


ReadKey();