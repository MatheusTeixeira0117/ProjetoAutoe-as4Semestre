using MySql.Data.MySqlClient;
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
    public partial class FormProcurarProduto : Form
    {
        public FormProcurarProduto()
        {
            InitializeComponent();
        }

        private void BtnProcurar_Click_1(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(TxtPesquisar.Text))
            {
                MessageBox.Show("Preencha o CPF corretamente!");
                return;
            }

            string id = TxtPesquisar.Text;

            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {
                string sql = "SELECT * FROM Produto WHERE id LIKE @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", "%" + id + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);


                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Nenhum Produto encontrado!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvProdutos.DataSource = null;
                        return;
                    }

                    dgvProdutos.DataSource = dt;
                }
            }
        }

        private void btnExcluir_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtPesquisar.Text))
            {
                MessageBox.Show("Preencha o CPF corretamente!");
                return;
            }

            if (MessageBox.Show("Deseja excluir este Produto?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {

                using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
                {
                    string sql = "DELETE FROM Produto WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", TxtPesquisar.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Produto excluído!");
                dgvProdutos.DataSource = null;
                dgvProdutos.Rows.Clear();


                TxtPesquisar.Text = "";
                TxtPesquisar.Focus();
            }
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (dgvProdutos.Rows.Count == 0)
            {
                MessageBox.Show("Nenhum dado para editar!");
                return;
            }

            if (MessageBox.Show("Deseja realmente editar os dados?",
                "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {
                con.Open();

                foreach (DataGridViewRow row in dgvProdutos.Rows)
                {
                    if (row.IsNewRow) continue;


                    if (row.Cells["id"].Value == null)
                        continue;

                    string sql = @"UPDATE Produto 
                           SET nome=@nome,
                               preco=@preco,
                               descricao=@descricao,
                               quantidadeEmEstoque=@quantidadeEmEstoque
                           WHERE id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", row.Cells["id"].Value);
                        cmd.Parameters.AddWithValue("@nome", row.Cells["nome"].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@preco", row.Cells["preco"].Value);
                        cmd.Parameters.AddWithValue("@descricao", row.Cells["descricao"].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@quantidadeEmEstoque", row.Cells["quantidadeEmEstoque"].Value);

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("Dados atualizados com sucesso!");



            dgvProdutos.DataSource = null;
            dgvProdutos.Rows.Clear();


            TxtPesquisar.Text = "";
            TxtPesquisar.Focus();
        }
    }
}
