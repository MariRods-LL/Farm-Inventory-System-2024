using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Modelo;
namespace Controle
{
    public class Cdl
    {

        public bool Cadastro(string cpf, string email, string nome, string endereco, string dt_nasc)
        {    // String de conexão com o banco de dados
            // !!! Substitua SEU_SERVIDOR, SEU_BANCO_DE_DADOS, SEU_USUARIO e SEU_SENHA pelos dados do servidor SQL Server.

            string connectionString = "Server=SEU_SERVIDOR;Database=SEU_BANCO_DE_DADOS;User Id=SEU_USUARIO;Password=SEU_SENHA;";


            // Comando SQL para inserir os dados
            string query = "INSERT INTO Usuarios(CPF, Nome,Email,Endereco, Dt_Nasc) VALUES(@CPF, @Nome, @Email, @Endereco, @Dt_Nasc)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Adiciona parâmetros para evitar SQL Injection
                    command.Parameters.AddWithValue("@CPF", cpf);
                    command.Parameters.AddWithValue("@Nome", nome);
                    command.Parameters.AddWithValue("@Rua", email);
                    command.Parameters.AddWithValue("@endereco", endereco);
                    command.Parameters.AddWithValue("@Dt_Nasc", dt_nasc);

                    try
                    {
                        connection.Open(); // Abre a conexão
                        int result = command.ExecuteNonQuery(); // Executa o comando

                        // Verifica se a inserção foi bem-sucedida
                        if (result > 0)
                        {
                            return true;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Erro: " + ex.Message);
                        return false;
                    }
                }
            }
            return false;
        }

        public bool BuscarUsuario(string cpf, string nome, string email, string endereco, string dataNasc)
        {
            string connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Usuarios WHERE CPF = @cpf OR Nome =" +
                    " @nome OR Email = @email OR Endereco = @endereco OR DataNascimento = @dataNasc";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@cpf", cpf);
                    command.Parameters.AddWithValue("@nome", nome);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@endereco", endereco);
                    command.Parameters.AddWithValue("@Dt_Nasc", dataNasc);

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        while (reader.Read())
                        {
                            Console.WriteLine($"ID: {reader["ID"]}, Nome: {reader["Nome"]}, Email: {reader["Email"]}, Endereço: {reader["Endereco"]}, Data de Nascimento: {reader["DataNascimento"]}");
                        }

                        reader.Close();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }
            return false;
        }

        public bool LoginUsuario( string nome, string senha)
        {
            string connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Usuarios WHERE  nome = @nome AND senha = @senha";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nome", nome);
                    command.Parameters.AddWithValue("@senha", senha);


                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        while (reader.Read())
                        {
                            // Console.WriteLine($"ID: {reader["ID"]}, Nome: {reader["Nome"]}, senha: {reader["senha"]}");
                        }

                        reader.Close();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }
            return false;






        }


    }
}
