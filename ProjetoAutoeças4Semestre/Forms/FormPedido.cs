using MySql.Data.MySqlClient;
using ProjetoAutoeças4Semestre.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoAutoeças4Semestre.Forms
{
    public partial class FormPedido : Form
    {
        public FormPedido()
        {
            InitializeComponent();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtPesquisar2.Text))
            {
                MessageBox.Show("Preencha o CPF corretamente!");
                return;
            }

            string id = TxtPesquisar2.Text;

            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {
                string sql = "SELECT id, nome, preco, quantidadeEmEstoque FROM Produto WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        con.Open();
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                MessageBox.Show("Nenhum Produto encontrado!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            while (reader.Read())
                            {
                                string nome = reader["nome"].ToString();
                                string produtoId = reader["id"].ToString();
                                decimal preco = reader.IsDBNull(reader.GetOrdinal("preco")) ? 0 : reader.GetDecimal("preco");
                                int estoque = reader.IsDBNull(reader.GetOrdinal("quantidadeEmEstoque")) ? 0 : reader.GetInt32("quantidadeEmEstoque");

                                string item;

                                if (estoque > 0)
                                {
                                   item = $"{produtoId} - {nome} - R$ {preco:F2}";
                                }
                                else
                                {
                                    item =  $"{produtoId} - {nome} - Indisponível no estoque";
                                }                                    
                                 

                                
                                lbItens.Items.Add(item);

                             
                                decimal valorAtual = 0;
                                decimal.TryParse(LblValor.Text, out valorAtual);
                                valorAtual += estoque > 0 ? preco : 0;
                                LblValor.Text = valorAtual.ToString("F2");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao acessar o banco: " + ex.Message);
                    }
                }
            }




        }

        private void BtnAddCliente_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(TxtPesquisar1.Text))
            {
                MessageBox.Show("Preencha o id corretamente!");
                return;
            }

            string id = TxtPesquisar1.Text;

            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {
                string sql = "SELECT * FROM Cliente WHERE id LIKE @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", "%" + id + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Nenhum cliente encontrado!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                   
                    lblNCliente.Text = dt.Rows[0]["nome"].ToString();

                    
                    lblData.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                }
            }

        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(TxtPesquisar1.Text))
            {
                MessageBox.Show("Selecione um cliente!");
                return;
            }

            if (lbItens.Items.Count == 0)
            {
                MessageBox.Show("Adicione produtos ao pedido!");
                return;
            }

            int clienteId;
            if (!int.TryParse(TxtPesquisar1.Text, out clienteId))
            {
                MessageBox.Show("ID de cliente inválido!");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {
                try
                {
                    con.Open();

                    decimal valorTotal = decimal.Parse(LblValor.Text.Replace("R$", "").Trim());
                    string sqlPedido = "INSERT INTO Pedido (clienteId, dataHora, valorTotal) VALUES (@clienteId, @dataHora, @valorTotal); SELECT LAST_INSERT_ID();";
                    int pedidoId;

                    using (MySqlCommand cmd = new MySqlCommand(sqlPedido, con))
                    {
                        cmd.Parameters.AddWithValue("@clienteId", clienteId);
                        cmd.Parameters.AddWithValue("@dataHora", DateTime.Now);
                        cmd.Parameters.AddWithValue("@valorTotal", valorTotal);

                        pedidoId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    var produtosAgrupados = lbItens.Items.Cast<string>()
                        .Select(item => item.Split('-')[0].Trim()) 
                        .GroupBy(id => id)
                        .Select(g => new
                        {
                            ProdutoId = int.Parse(g.Key),
                            Quantidade = g.Count()
                        })
                        .ToList();

                    foreach (var item in produtosAgrupados)
                    {
                        string sqlProduto = "INSERT INTO Pedido_Produto (pedidoId, produtoId, quantidade) VALUES (@pedidoId, @produtoId, @quantidade)";
                        using (MySqlCommand cmdProd = new MySqlCommand(sqlProduto, con))
                        {
                            cmdProd.Parameters.AddWithValue("@pedidoId", pedidoId);
                            cmdProd.Parameters.AddWithValue("@produtoId", item.ProdutoId);
                            cmdProd.Parameters.AddWithValue("@quantidade", item.Quantidade);
                            cmdProd.ExecuteNonQuery();
                        }
                    }

                   
                    MessageBox.Show("Pedido finalizado com sucesso!");
                    lblData.Text = " ";
                    lbItens.Items.Clear();
                    LblValor.Text = "0.00";
                    lblNCliente.Text = "";
                    TxtPesquisar1.Clear();
                    TxtPesquisar2.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao finalizar pedido: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblData.Text = " ";
            lbItens.Items.Clear();
            LblValor.Text = "0.00";
            lblNCliente.Text = "";
            TxtPesquisar1.Clear();
            TxtPesquisar2.Clear();
        }
    }

}



    
