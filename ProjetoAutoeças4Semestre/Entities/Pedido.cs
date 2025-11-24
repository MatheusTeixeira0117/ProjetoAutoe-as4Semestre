using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ProjetoAutoeças4Semestre.Entities
{
    internal class Pedido
    {
        // Campos privados
        private Cliente cliente { get; set; }
        private DateTime dataHora { get; set; }
        private List<Produto> produtos { get; set; } = new List<Produto>();
        private double valorTotal { get; set; }

        // Propriedades públicas para acesso via get
        public Cliente Cliente => cliente;
        public DateTime DataHora => dataHora;
        public List<Produto> Produto => produtos;
        public double ValorTotal => valorTotal;

        // Construtor
        public Pedido(Cliente cliente, DateTime dataHora, List<Produto> produtos, double valorTotal)
        {
            this.cliente = cliente;
            this.dataHora = dataHora;
            this.produtos = produtos;
            this.valorTotal = valorTotal;
        }

    }
}

