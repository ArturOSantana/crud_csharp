using System;
using MySql.Data.MySqlClient;

namespace program
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("====== BEM VINDO ======");
            Console.WriteLine("SISTEMA DE CADASTRO DE ALUNOS");

            try
            {
                using MySqlConnection conexao = new MySqlConnection("server=127.0.0.1;uid=root;pwd=root;database=escola");
            }
            catch (Exception erroConexao)
            {
                Console.WriteLine($"erro ao Conectar. {erroConexao.Message}");
            }
            string x1 = null;
            Aluno modelo = new Aluno("", 0, "");
            do
            {

                Console.WriteLine("Escolha uma Opção:");
                Console.WriteLine("1 - Cadastrar novo Aluno");
                Console.WriteLine("2 - Mostrar Alunos");
                Console.WriteLine("3 - Atualizar Informação do Aluno");
                Console.WriteLine("4 - Excluir aluno");
                Console.WriteLine("5 - Exibir Total de alunos");
                Console.WriteLine("0 - Sair");
                x1 = Console.ReadLine();

                switch (x1)
                {
                    case "1":
                        Console.WriteLine("Qual o nome do Aluno:");
                        string n = Console.ReadLine();
                        Console.WriteLine($"Idade do Aluno {n} :");
                        int i = int.Parse(Console.ReadLine());
                        Console.WriteLine("Nome do Curso:");
                        string c = Console.ReadLine();
                        Aluno a = new Aluno(n, i, c);
                        a.adicionarBanco();

                        break;
                    case "2":
                        modelo.mostrarAlunos();
                        break;
                    case "3":
                        modelo.alterarAluno();
                        break;

                    case "4":
                        modelo.deletarAluno();
                        break;

                    case "5":
                        modelo.contarAlunos();
                        break;

                    case "0":

                        break;

                    default:
                        Console.WriteLine("Opção Invalida");
                        break;
                }

            } while (x1 != "0");


        }
    }
}