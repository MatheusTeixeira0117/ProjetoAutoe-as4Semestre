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
    public partial class FormProduto : Form
    {
        public FormProduto()
        {
            InitializeComponent();
        }

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                Produto CadProduto = new Produto(TxtNome.Text, double.Parse(TxtPreco.Text), TxtDescricao.Text, int.Parse(TxtQuantidade.Text));

                if (!TxtNome.Text.Equals("") && !TxtPreco.Text.Equals("")  && !TxtDescricao.Text.Equals("") && !TxtQuantidade.Text.Equals(""))
                {

                    if (CadProduto.cadastrarNovoProduto())
                    {
                        MessageBox.Show("Novo produto cadastrado com sucesso!");
                        TxtNome.Clear();
                        TxtPreco.Clear();
                        TxtDescricao.Clear();
                        TxtQuantidade.Clear();
                        TxtNome.Focus();

                    }
                    else
                    {
                        MessageBox.Show("Não foi possível cadastrar novo produto!");
                    }
                }
                else
                {
                    MessageBox.Show("Favor preencher os campos corretamente");
                    TxtNome.Clear();
                    TxtPreco.Clear();
                    TxtDescricao.Clear();
                    TxtQuantidade.Clear();
                    TxtNome.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Favor preencher os campos corretamente " + ex.Message);
            }
        }
    }
}
