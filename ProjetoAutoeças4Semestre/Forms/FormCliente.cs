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
    public partial class FormCliente : Form
    {
        public FormCliente()
        {
            InitializeComponent();
        }

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente CadCliente = new Cliente(TxtNome.Text, TxtEmail.Text, int.Parse(TxtCpf.Text), int.Parse(TxtTelefone.Text), TxtLogradouro.Text);
                if (!TxtNome.Text.Equals("") && !TxtEmail.Text.Equals("") && !TxtCpf.Text.Equals("") && !TxtTelefone.Text.Equals("") && !TxtLogradouro.Text.Equals(""))
                {

                    if (CadCliente.cadastrarNovoCliente())
                    {
                        MessageBox.Show("Novo cliente cadastrado com sucesso!");
                        TxtNome.Clear();
                        TxtEmail.Clear();
                        TxtCpf.Clear();
                        TxtTelefone.Clear();
                        TxtLogradouro.Clear();
                        TxtNome.Focus();

                    }
                    else
                    {
                        MessageBox.Show("Não foi possível cadastrar novo cliente!");
                    }
                }
                else
                {
                    MessageBox.Show("Favor preencher os campos corretamente");
                    TxtNome.Clear();
                    TxtEmail.Clear();
                    TxtCpf.Clear();
                    TxtTelefone.Clear();
                    TxtLogradouro.Clear();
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
