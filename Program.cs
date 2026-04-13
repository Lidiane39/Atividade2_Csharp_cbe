using System;

namespace Atividade
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Informar Nome:");
            string nome = Console.ReadLine();

            Console.WriteLine("Informar Endereco:");
            string endereco = Console.ReadLine();

            Console.WriteLine("Digite f para Pessoa Fisica ou j para Juridica:");
            string tipo = Console.ReadLine();

            if (tipo == "f")
            {
                PessoaFisica pf = new PessoaFisica();
                pf.Nome = nome;
                pf.Endereco = endereco;

                Console.WriteLine("Informar CPF:");
                pf.Cpf = Console.ReadLine();

                Console.WriteLine("Informar RG:");
                pf.Rg = Console.ReadLine();

                Console.WriteLine("Informar valor da compra:");
                pf.Valor = float.Parse(Console.ReadLine());

                pf.PagarImposto(pf.Valor);

                Console.WriteLine("Nome: " + pf.Nome);
                Console.WriteLine("Endereco: " + pf.Endereco);
                Console.WriteLine("CPF: " + pf.Cpf);
                Console.WriteLine("RG: " + pf.Rg);
                Console.WriteLine("Valor da compra: " + pf.Valor.ToString("c"));
                Console.WriteLine("Valor do imposto: " + pf.ValorImposto.ToString("c"));
                Console.WriteLine("Total a pagar: " + pf.Total.ToString("c"));
            }
            else if (tipo == "j")
            {
                PessoaJuridica pj = new PessoaJuridica();
                pj.Nome = nome;
                pj.Endereco = endereco;

                Console.WriteLine("Informar CNPJ:");
                pj.Cnpj = Console.ReadLine();

                Console.WriteLine("Informar IE:");
                pj.Ie = Console.ReadLine();

                Console.WriteLine("Informar valor da compra:");
                pj.Valor = float.Parse(Console.ReadLine());

                pj.PagarImposto(pj.Valor);

                Console.WriteLine("Nome: " + pj.Nome);
                Console.WriteLine("Endereco: " + pj.Endereco);
                Console.WriteLine("CNPJ: " + pj.Cnpj);
                Console.WriteLine("IE: " + pj.Ie);
                Console.WriteLine("Valor da compra: " + pj.Valor.ToString("c"));
                Console.WriteLine("Valor do imposto: " + pj.ValorImposto.ToString("c"));
                Console.WriteLine("Total a pagar: " + pj.Total.ToString("c"));
            }
            else
            {
                Console.WriteLine("Valor informado de forma incorreta");
            }
        }
    }
}