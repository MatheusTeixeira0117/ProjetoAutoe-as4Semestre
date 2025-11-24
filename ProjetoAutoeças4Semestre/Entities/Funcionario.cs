using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoAutoeças4Semestre
{
    internal class Funcionario
    {
       
        private string nome { get; set; }
        private string email { get; set; }
        private string cpf { get; set; }
        private string senha {  get; set; }

        public Funcionario(String email, String senha)
        {  
            this.email = email;
            this.senha = senha;
        }

        public Funcionario(string nome, string email, string cpf, string senha)
        {
            this.nome = nome;
            this.email = email;
            this.cpf = cpf;
            this.senha = senha;
        }

        public bool cadastrarNovoFuncionario()
        {
            try
            {
                MySqlConnection mySqlConnect = new MySqlConnection(ConecxaoBanco.conexaoBanco);
                mySqlConnect.Open();

                String insert = $"Insert Into funcionario (nome,email,cpf,senha) " +
                    $"values ('{nome}','{email}','{cpf}','{senha}')";

                MySqlCommand mySqlCommand = mySqlConnect.CreateCommand();
                mySqlCommand.CommandText = insert;

                mySqlCommand.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Algo deu errado!" + ex.Message);
                return false;
            }
        }

        public bool loginFuncionario()
        {
            try
            {
                using (MySqlConnection mySqlConnect = new MySqlConnection(ConecxaoBanco.conexaoBanco))
                {
                    mySqlConnect.Open();

                    string sql = "SELECT * FROM funcionario WHERE email = @Email AND senha = @Senha";

                    using (MySqlCommand cmd = new MySqlCommand(sql, mySqlConnect))
                    {
                        cmd.Parameters.AddWithValue("@Email", this.email);
                        cmd.Parameters.AddWithValue("@Senha", this.senha);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            return reader.Read(); // true se encontrou
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro no Banco de dados - Método Loginfuncionario: " + ex.Message);
                return false;
            }
        }

    }
}
