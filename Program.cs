using System;
using System.Collections.Generic;
using System.Linq;
using Aula04Colecoes.Models;

namespace Aula04Colecoes
{
    internal class Program
    {
        static List<Funcionario> lista = new List<Funcionario>();

        static void Main(string[] args)
        {
            // Cria e popula a lista de funcionários
            CriaLista();

            // Permite alterar os dados de cada funcionário diretamente
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"\nAlterando dados do funcionário {lista[i].Nome} (ID {lista[i].Id})");

                Console.Write("Novo nome (ou Enter para manter): ");
                string novoNome = Console.ReadLine();
                if (!string.IsNullOrEmpty(novoNome))
                    lista[i].Nome = novoNome;

                Console.Write("Novo salário (ou Enter para manter): ");
                string novoSalario = Console.ReadLine();
                if (!string.IsNullOrEmpty(novoSalario))
                    lista[i].Salario = decimal.Parse(novoSalario);

                Console.Write("Nova data de admissão (dd/MM/yyyy ou Enter para manter): ");
                string novaData = Console.ReadLine();
                if (!string.IsNullOrEmpty(novaData))
                    lista[i].DataAdmissao = DateTime.Parse(novaData);
            }

            // Solicita ao usuário um ID para buscar um funcionário específico
            Console.WriteLine("\nDigite um id:");
            int idDigitado = int.Parse(Console.ReadLine());
            ObterPorID(idDigitado);

            ContarFuncionarios();
            SomarSalarios();
            ExibirLista();
        }

        public static void ObterPorID(int id)
        {
            Funcionario fbusca = lista.Find(x => x.Id == id);
            Console.WriteLine($"Encontrado: {fbusca.Nome}");
        }

        public static void ContarFuncionarios()
        {
            Console.WriteLine($"Existem {lista.Count()} funcionários.");
        }

        public static void SomarSalarios()
        {
            decimal somatorio = lista.Sum(x => x.Salario);
            Console.WriteLine($"A soma dos salários é {somatorio:C2}.");
        }

        public static void ExibirLista()
        {
            Console.WriteLine("\n=== Lista de Funcionários ===");
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine("===============================");
                Console.WriteLine($"Id: {lista[i].Id}");
                Console.WriteLine($"Nome: {lista[i].Nome}");
                Console.WriteLine($"CPF: {lista[i].Cpf}");
                Console.WriteLine($"Admissão: {lista[i].DataAdmissao:dd/MM/yyyy}");
                Console.WriteLine($"Salário: {lista[i].Salario:C2}");
                Console.WriteLine($"Tipo: {lista[i].TipoFuncionario}");
                Console.WriteLine("===============================");
            }
        }

        public static void CriaLista()
        {
            Funcionario f1 = new Funcionario();
            f1.Id = 1; f1.Nome = "Neymar"; f1.Cpf = "12345678910"; f1.DataAdmissao = DateTime.Parse("01/01/2000"); f1.Salario = 100000M; f1.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;
            Funcionario f2 = new Funcionario();
            f2.Id = 2; f2.Nome = "Cristiano Ronaldo"; f2.Cpf = "22345678910"; f2.DataAdmissao = DateTime.Parse("02/02/2002"); f2.Salario = 200000M; f2.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;
            Funcionario f3 = new Funcionario();
            f3.Id = 3; f3.Nome = "Messi"; f3.Cpf = "32345678910"; f3.DataAdmissao = DateTime.Parse("03/03/2003"); f3.Salario = 300000M; f3.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;
            Funcionario f4 = new Funcionario();
            f4.Id = 4; f4.Nome = "Mbappe"; f4.Cpf = "42345678910"; f4.DataAdmissao = DateTime.Parse("04/04/2004"); f4.Salario = 400000M; f4.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;
            Funcionario f5 = new Funcionario();
            f5.Id = 5; f5.Nome = "Lewa"; f5.Cpf = "52345678910"; f5.DataAdmissao = DateTime.Parse("05/05/2005"); f5.Salario = 500000M; f5.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;
            Funcionario f6 = new Funcionario();
            f6.Id = 6; f6.Nome = "Mephis"; f6.Cpf = "62345678910"; f6.DataAdmissao = DateTime.Parse("06/06/2006"); f6.Salario = 600000M; f6.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            lista.Add(f1); lista.Add(f2); lista.Add(f3); lista.Add(f4); lista.Add(f5); lista.Add(f6);
        }
    }
}