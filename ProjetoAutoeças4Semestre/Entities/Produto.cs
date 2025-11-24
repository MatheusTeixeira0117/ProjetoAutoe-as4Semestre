using MySql.Data.MySqlClient;
using Org.BouncyCastle.Math.EC.Multiplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ProjetoAutoeças4Semestre.Entities
{
    internal class Produto
    {
        private string nome {  get; set; }
        private double preco { get; set; }
        private string descricao {  get; set; }
        private int quantidadeEmEstoque { get; set; }

        public Produto(string nome, double preco, string descricao, int quantidadeEmEstoque)
        {
            this.nome = nome;
            this.preco = preco;
            this.descricao = descricao;
            this.quantidadeEmEstoque = quantidadeEmEstoque;
        }

        public bool cadastrarNovoProduto()
        {
            try
            {
                MySqlConnection mySqlConnect = new MySqlConnection(ConecxaoBanco.conexaoBanco);
                mySqlConnect.Open();

                String insert = $"Insert Into Produto (nome,preco,descricao,quantidadeEmEstoque) " +
                    $"values ('{nome}','{preco}','{descricao}','{quantidadeEmEstoque}')";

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
