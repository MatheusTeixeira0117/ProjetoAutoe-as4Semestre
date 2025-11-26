using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace ProjetoAutoeças4Semestre.Forms
{
    public partial class FormProcuraPedido : Form
    {
        public FormProcuraPedido()
        {
            InitializeComponent();
        }

        private void BtnProcurar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtPesquisa.Text))
            {
                MessageBox.Show("Preencha o id corretamente!");
                return;
            }

            string id = TxtPesquisa.Text;

            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {

                string sqlPedido = "SELECT id, clienteId, dataHora, valorTotal FROM Pedido WHERE id = @id";

                using (MySqlCommand cmdPedido = new MySqlCommand(sqlPedido, con))
                {
                    cmdPedido.Parameters.AddWithValue("@id", id);

                    try
                    {
                        con.Open();

                        using (MySqlDataReader reader = cmdPedido.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                MessageBox.Show("Nenhum pedido encontrado!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            
                            int clienteId = 0;
                            DateTime dataHora = DateTime.MinValue;
                            decimal valorTotal = 0;

                            while (reader.Read())
                            {
                                clienteId = reader.GetInt32("clienteId");
                                dataHora = reader.GetDateTime("dataHora");
                                valorTotal = reader.GetDecimal("valorTotal");
                            }

                            
                            reader.Close();

                            
                            string nomeCliente = GetNomeCliente(clienteId, con);

                            
                            LbPedido.Items.Clear();
                            string pedidoInfo = $"Pedido #{id} - Cliente: {nomeCliente} - Data: {dataHora:dd/MM/yyyy HH:mm} - Valor Total: {valorTotal:C}";
                            LbPedido.Items.Add(pedidoInfo);

                            
                            ListarProdutosDoPedido(id);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao acessar o banco: " + ex.Message);
                    }
                }
            }
        }

        private string GetNomeCliente(int clienteId, MySqlConnection con)
        {
            string nomeCliente = "Cliente não encontrado";
            string sql = "SELECT nome FROM Cliente WHERE id = @id";

            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", clienteId);

                try
                {
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        nomeCliente = result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar o nome do cliente: " + ex.Message);
                }
            }

            return nomeCliente;
        }

        private void ListarProdutosDoPedido(string idPedido)
        {
            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {
              
                string sqlProdutos = @"
            SELECT 
                p.id AS ProdutoID, 
                p.nome AS ProdutoNome, 
                pp.quantidade AS Quantidade, 
                p.preco AS Preco
            FROM 
                Pedido_Produto pp
            INNER JOIN 
                Produto p ON pp.produtoId = p.id
            WHERE 
                pp.pedidoId = @idPedido";

                using (MySqlCommand cmdProdutos = new MySqlCommand(sqlProdutos, con))
                {
                    cmdProdutos.Parameters.AddWithValue("@idPedido", idPedido);

                    try
                    {
                        con.Open();
                        using (MySqlDataReader reader = cmdProdutos.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                MessageBox.Show("Nenhum produto encontrado para este pedido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                         
                            while (reader.Read())
                            {
                                string nomeProduto = reader["ProdutoNome"].ToString();
                                int produtoId = reader.GetInt32("ProdutoID");
                                decimal preco = reader.GetDecimal("Preco");
                                int quantidade = reader.GetInt32("Quantidade");

                                string item = $"{produtoId} - {nomeProduto} - Quantidade: {quantidade} - R$ {preco:F2}";

                                
                                LbPedido.Items.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao acessar os produtos: " + ex.Message);
                    }
                }
            }
        }

    }
}
