using System;
using MySql.Data.MySqlClient;
class Aluno
{

    //CRIE OS ATRIBUTOS
    public string nome { set; get; }
    public int idade { set; get; }
    public string curso { set; get; }

    // CONSTRUCTOR 
    public Aluno(string n, int i, string c)
    {
        nome = n;
        idade = i;
        curso = c;

    }


    //Conexão com o banco OBS -> depois pensar em uma forma mais elegante de fazer isso 

    //Metodos para Trabalhar com o Banco, pensei em salvar essa informações na classe aluno, pois parece mais facil e mais seguro para manipular.



    MySqlConnection conexao = new MySqlConnection("server=localhost;uid=root;pwd=root;database=escola");





    public void adicionarBanco()
    {
        try //VERIFICA E TENTA
        {
            conexao.Open();
            string sql = "INSERT INTO alunos(nome, idade, curso) VALUES (@nome,@idade,@curso);";
            using MySqlCommand cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@nome", nome);
            cmd.Parameters.AddWithValue("@idade", idade);
            cmd.Parameters.AddWithValue("@curso", curso);
            cmd.ExecuteNonQuery();
            conexao.Close(); //FECHA A CONEXAO 
        }
        catch (Exception erroAdd) //CAPTURA O ERRO 
        {

            Console.WriteLine("Erro ao adicionar ao Banco" + erroAdd.Message);
        }

        conexao.Close();
    }

    public void mostrarAlunos()
    {
        try
        {
            conexao.Open(); // Abri Banco
            string sql = "SELECT id,nome, idade FROM alunos;"; // Ação para executar no banco
            using MySqlCommand cmd = new MySqlCommand(sql, conexao); // envia o comando para o banco
            using MySqlDataReader rdr = cmd.ExecuteReader(); // Executa o comando, para que retorne a leitura de dados

            while (rdr.Read()) // Laço para verificar linha por linha enquanto tiver algo na linha
            {

                int id = Convert.ToInt32(rdr["id"]); // Pego o id converto para int e armazeno em uma variavel
                string nome = rdr.GetString("nome"); // pego o nome, e armazeno em uma varivel
                int idade = Convert.ToInt32(rdr["idade"]); // Converto a idade e armazeno em uma varivel do tipo int

                Console.WriteLine($"ID:{id}| NOME: {nome} | IDADE: {idade}");

            }
            rdr.Close(); //FECHA A LEITURA
        }
        catch (Exception erroSelect)
        {
            Console.WriteLine("Erro ao Executar o SELECT" + erroSelect.Message);
        }
        conexao.Close();


    }

    public void alterarAluno()
    {
        string opt = null; //OPÇÃO PARA ALTERAR


        Console.WriteLine("Escolha o que quer alterar:");
        Console.WriteLine("1 - Nome");
        Console.WriteLine("2 - Idade");
        Console.WriteLine("3 - Curso");
        Console.WriteLine("4 - Ambos");
        Console.WriteLine("Q - Cancelar Operação");
        opt = Console.ReadLine().ToUpper();
        string sql = ""; //VARIAVEL QUE VAI RECEBER A LINHA DE COMANDO DO SQL
        string novoNome = ""; // o novo nome
        int novaIdade = 0;
        int id = 0;
        string novoCurso = "";

        switch (opt) // CRIE um SWITCH PARA O USUARIO PODER ESCOLHER O QUE QUER ALTERAR
        {
            case "1":
                sql = "UPDATE alunos SET nome = @nome WHERE @id;";
                Console.WriteLine("Digite o ID do Aluno:");
                id = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite o novo nome:");
                novoNome = Console.ReadLine();
                break;

            case "2":
                sql = "UPDATE alunos SET idade = @idade WHERE @id;";
                Console.WriteLine("Digite o ID do Aluno:");
                id = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite a nova Idade");
                novaIdade = int.Parse(Console.ReadLine());
                break;

            case "3":
                sql = "UPDATE alunos SET curso = @curso WHERE @id;";
                Console.WriteLine("Digite o ID do Aluno:");
                id = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite o novo curso");
                novoCurso = Console.ReadLine();
                break;

            case "4":
                sql = "UPDATE alunos SET nome = @nome, idade = @idade WHERE @id;";
                Console.WriteLine("Digite o ID do Aluno:");
                id = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite o novo nome:");
                novoNome = Console.ReadLine();
                Console.WriteLine("Digite a nova Idade");
                novaIdade = int.Parse(Console.ReadLine());
                break;

            case "Q":
                Console.WriteLine("Cancelando operação");
                break;

            default:
                Console.WriteLine("Escolha Invalida");
                break;
        }

        try // ele tenta 
        {
            conexao.Open(); // Abrir conexao
            MySqlCommand cmd = new MySqlCommand(sql, conexao); // Cria o que comanda
            cmd.Parameters.AddWithValue("@nome", novoNome); // Define parametros
            cmd.Parameters.AddWithValue("@idade", novaIdade); /// Define parametros, assim não preciso colocar a variavel diretamente no sql
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery(); // insere
            conexao.Close(); // fecha conexão


        }
        catch (Exception ErroUpdate) // captura o erro de Update
        {
            Console.WriteLine("Erro em atualizar dados" + ErroUpdate.Message);
        }

    }

    public void deletarAluno()
    {
        Console.WriteLine("Digite o ID do Aluno que será removido:");
        int idpesq = int.Parse(Console.ReadLine());

        try
        {
            conexao.Open(); //ABRE A CONEXÃO
            string sqlverifica = "SELECT * FROM alunos WHERE id=@id;";
            using MySqlCommand cmdverifica = new MySqlCommand(sqlverifica, conexao);
            cmdverifica.Parameters.AddWithValue("@id", idpesq);
            using MySqlDataReader rdr = cmdverifica.ExecuteReader();
            while (rdr.Read())
            {
                int id = Convert.ToInt32(rdr["id"]); // pega o id e converte 
                string nome = rdr.GetString("nome");// mostra o nome que esta armazenado na linha
                int idade = Convert.ToInt32(rdr["idade"]); // converte e mostra a idade
                string curso = rdr.GetString("curso"); // mostra o curso que esta na linha

                Console.WriteLine($"ID{id} | Nome:{nome} | Idade:{idade} | Curso: {curso}"); //Mostra o aluno que vai ser deletado/removido
            }
            Console.WriteLine("Deseja deletar esse Aluno ? (S/N)"); // QUESTIONA SE O USUARIO QUER MESMO EXCUIR 
            string es = Console.ReadLine().ToUpper();
            rdr.Close();
            if (es == "S") //Continua a remoção
            {
                string sqlDelete = "DELETE FROM alunos WHERE id=@id;"; //STRING PARA REMOVER
                using MySqlCommand cmd = new MySqlCommand(sqlDelete, conexao); //APONTA AONDE E QUAL COMANDO 
                cmd.Parameters.AddWithValue("@id", idpesq); // PARAMETRO
                cmd.ExecuteNonQuery(); // EXECUTA
                Console.WriteLine($"Aluno do ID {idpesq}");
            }
            else
            {
                Console.WriteLine("Remoção Cancelada");
            }

            conexao.Close();


        }
        catch (Exception erroDelete)
        {
            Console.WriteLine($"Erro ao remover aluno {idpesq}" + erroDelete.Message); // Captura o erro com ID
        }
    }

    public void contarAlunos()
    {
        try
        {
            conexao.Open(); // ABRE CONEXAO
            string sql = "SELECT COUNT(*) FROM alunos;";//VAI SER USADO PARA MOSTRAR O QUE TEM QUE SER FEITO
            using MySqlCommand cmd = new MySqlCommand(sql, conexao); //AONDE E COM QUAL CONEXAO
            object resultado = cmd.ExecuteScalar(); //CRIA UM OBJETO QUE EXECUTA O CMD e ARMAZENA O RESULTADO
            int r = Convert.ToInt32(resultado); //CONVERTE O RESULTADO EM UMA VARIALVEL INT CHAMADA r
            if (r == 0) // SE FOR 0 AVISA:
            {
                Console.WriteLine("Sem Alunos Cadastrados");
            }
            else if (r == 1) //SE FOR 1 AVISA:
            {
                Console.WriteLine($"Há um total de {r} aluno cadastrado");
            }
            else //SE FOR 2 AVISA:
            {
                Console.WriteLine($"Há um total de {r} alunos cadastrados");
            }

        }
        catch (Exception erroContagem)
        {
            Console.WriteLine("Erro a Executar a contagem" + erroContagem.Message);
        }
        conexao.Close();
    }



}