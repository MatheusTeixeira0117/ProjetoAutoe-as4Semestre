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
    public partial class FormProcuraCliente : Form
    {
        public FormProcuraCliente()
        {
            InitializeComponent();
        }

        private void BtnProcurar_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(TxtPesquisar.Text.Trim(), out int idCliente))
            {
                MessageBox.Show("Preencha o ID corretamente!");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
            {
                string sql = "SELECT * FROM Cliente WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idCliente);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Nenhum cliente encontrado!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvClientes.DataSource = null;
                        dgvClientes.Rows.Clear();
                        TxtPesquisar.Text = "";
                        TxtPesquisar.Focus();
                        return;
                    }

                    dgvClientes.DataSource = dt;
                }
            }

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtPesquisar.Text))
            {
                MessageBox.Show("Preencha o CPF corretamente!");
                return;
            }

            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Selecione um cliente para excluir!");
                return;
            }

            if (MessageBox.Show("Deseja excluir este cliente?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int idCliente = Convert.ToInt32(dgvClientes.CurrentRow.Cells["id"].Value);

                using (MySqlConnection con = new MySqlConnection(ConecxaoBanco.conexaoBanco))
                {
                    string sql = "DELETE FROM Cliente WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", idCliente);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente excluído!");

                dgvClientes.DataSource = null;
                dgvClientes.Rows.Clear();
                TxtPesquisar.Text = "";
                TxtPesquisar.Focus();
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.Rows.Count == 0)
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

                foreach (DataGridViewRow row in dgvClientes.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["id"].Value == null) continue;

                    string sql = @"UPDATE Cliente 
                       SET nome=@nome,
                           email=@email,
                           cpf=@cpf,
                           telefone=@telefone,
                           logradouro=@logradouro
                       WHERE id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", row.Cells["id"].Value);
                        cmd.Parameters.AddWithValue("@nome", row.Cells["nome"].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@email", row.Cells["email"].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@cpf", row.Cells["cpf"].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@telefone", row.Cells["telefone"].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@logradouro", row.Cells["logradouro"].Value?.ToString() ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("Dados atualizados com sucesso!");

           
            dgvClientes.DataSource = null;
            dgvClientes.Rows.Clear();
            TxtPesquisar.Text = "";
            TxtPesquisar.Focus();
        }
    }
       
}

