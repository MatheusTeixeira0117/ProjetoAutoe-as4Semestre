using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ProjetoAutoeças4Semestre.Entities
{
    internal class Cliente
    {
        private string nome { get; set; }
        private string email { get; set; }
        private int cpf {  get; set; }
        private int telefone { get; set; }
        private string logradouro { get; set; }
        
        public Cliente(string nome, string email, int cpf, int telefone, string logradouro)
        {
            this.nome = nome;
            this.email = email;
            this.cpf = cpf;
            this.telefone = telefone;
            this.logradouro = logradouro;
        }


        public bool cadastrarNovoCliente()
        {
            try
            {
                MySqlConnection mySqlConnect = new MySqlConnection(ConecxaoBanco.conexaoBanco);
                mySqlConnect.Open();

                String insert = $"Insert Into Cliente (nome,email,cpf,telefone,logradouro) " +
                    $"values ('{nome}','{email}','{cpf}','{telefone}','{logradouro}')";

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
    }
}
