using System;
using Aula04Colecoes.Models;

namespace Aula04Colecoes
{
    internal class Program
    {
        static List<Funcionario> lista = new List<Funcionario>();

        static void Main(string[] args)
        {
            CriarLista();

            Console.WriteLine("Digite um id");
            int idDigitado = int.Parse(Console.ReadLine());
            ObterPorId(idDigitado);
            ContarFuncionarios();
            SomarSalarios();
            AdicionarFuncionario();
            ExibirLista();
        }

        public static void ExemplosListasColecoes()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("********* Exemplos - Aula03 Listas e Coleções ********");
            Console.WriteLine("==============================================");
            CriasLista();
            int opcaoEscolhida = 0;
            do
            {
             Console.WriteLine("==============================================");

             Console.WriteLine("---Digite o nú")
             Console.WriteLine
             Console.WriteLine
             Console.WriteLine
             Console.WriteLine
            }
        }

        public static void AdicionarFuncionario()
        {
            Funcionario f = new Funcionario();

            Console.WriteLine("Digite o nome: ");
            f.Nome = Console.ReadLine();

            Console.WriteLine("Digite o salário: ");
            f.Salario = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Digite a data de admissão: ");
            f.DataAdmissao = DateTime.Parse(Console.ReadLine());

            if (string.IsNullOrEmpty(f.Nome))
            {
                Console.WriteLine("O nome deve ser preenchido");
                return;
            }
            else if (f.Salario == 0)
            {
                Console.WriteLine("Valor do salário não pode ser 0");
                return;
            }
            else
            {
                lista.Add(f);
                ExibirLista();
            }
        }

        public static void ExibirLista()
        {
            string dados = "";
            for (int i = 0; i < lista.Count; i++)
            {
                dados += "=====================\n";
                dados += string.Format("Id: {0} \n", lista[i].Id);
                dados += string.Format("Nome: {0} \n", lista[i].Nome);
                dados += string.Format("CPF: {0} \n", lista[i].Cpf);
                dados += string.Format("Admissão: {0:dd:MM/yyyy} \n", lista[i].DataAdmissao);
                dados += string.Format("Salário: {0:c2} \n", lista[i].Salario);
                dados += string.Format("Tipo: {0} \n", lista[i].TipoFuncionario);
                dados += "=====================\n";
            }
            Console.WriteLine(dados);
        }

        public static void ContarFuncionarios()
        {
            int qtd = lista.Count();
            Console.WriteLine($"Existem {qtd} funcionários.");
        }

        public static void SomarSalarios()
        {
            decimal somatorio = lista.Sum(x => x.Salario);
            Console.WriteLine(string.Format("A soma dos salários e  {0:c2}.", somatorio));
        }

        public static void ObterPorId(int id)
        {
            Funcionario fBusca = lista.Find(x => x.Id == id);
            Console.WriteLine($" {fBusca.Nome}");
        }

        public static void CriarLista()
        {
            Funcionario f1 = new Funcionario();
            f1.Id = 1;
            f1.Nome = "Neymar";
            f1.Cpf = "12345678910";
            f1.DataAdmissao = DateTime.Parse("01/01/2000");
            f1.Salario = 100.00M;
            f1.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f2 = new Funcionario();
            f2.Id = 2;
            f2.Nome = "Cristiano Ronaldo";
            f2.Cpf = "12345678911";
            f2.DataAdmissao = DateTime.Parse("01/01/2000");
            f2.Salario = 100.00M;
            f2.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f3 = new Funcionario();
            f3.Id = 3;
            f3.Nome = "Messi";
            f3.Cpf = "12345678912";
            f3.DataAdmissao = DateTime.Parse("01/01/2000");
            f3.Salario = 100.00M;
            f3.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f4 = new Funcionario();
            f4.Id = 4;
            f4.Nome = "Mbappe";
            f4.Cpf = "12345678913";
            f4.DataAdmissao = DateTime.Parse("01/01/2000");
            f4.Salario = 100.00M;
            f4.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f5 = new Funcionario();
            f5.Id = 5;
            f5.Nome = "Lewa";
            f5.Cpf = "12345678914";
            f5.DataAdmissao = DateTime.Parse("01/01/2000");
            f5.Salario = 100.00M;
            f5.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f6 = new Funcionario();
            f6.Id = 6;
            f6.Nome = "Memphis";
            f6.Cpf = "12345678915";
            f6.DataAdmissao = DateTime.Parse("01/01/2000");
            f6.Salario = 100.00M;
            f6.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            lista.Add(f1);
            lista.Add(f2);
            lista.Add(f3);
            lista.Add(f4);
            lista.Add(f5);
            lista.Add(f6);
        }

    }
}