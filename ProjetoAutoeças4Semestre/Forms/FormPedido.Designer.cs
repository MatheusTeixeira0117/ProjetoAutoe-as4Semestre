namespace ProjetoAutoeças4Semestre.Forms
{
    partial class FormPedido
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.TxtPesquisar1 = new System.Windows.Forms.TextBox();
            this.LblTID = new System.Windows.Forms.Label();
            this.BtnAddCliente = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblData = new System.Windows.Forms.Label();
            this.lblNCliente = new System.Windows.Forms.Label();
            this.lbItens = new System.Windows.Forms.ListBox();
            this.lblTCliente = new System.Windows.Forms.Label();
            this.lblTData = new System.Windows.Forms.Label();
            this.LblTItens = new System.Windows.Forms.Label();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.lblValorTotal = new System.Windows.Forms.Label();
            this.LblValor = new System.Windows.Forms.Label();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.TxtPesquisar2 = new System.Windows.Forms.TextBox();
            this.lblTIDProduto = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // TxtPesquisar1
            // 
            this.TxtPesquisar1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtPesquisar1.Location = new System.Drawing.Point(19, 63);
            this.TxtPesquisar1.Name = "TxtPesquisar1";
            this.TxtPesquisar1.Size = new System.Drawing.Size(95, 30);
            this.TxtPesquisar1.TabIndex = 17;
            // 
            // LblTID
            // 
            this.LblTID.AutoSize = true;
            this.LblTID.BackColor = System.Drawing.Color.Transparent;
            this.LblTID.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTID.Location = new System.Drawing.Point(12, 23);
            this.LblTID.Name = "LblTID";
            this.LblTID.Size = new System.Drawing.Size(100, 37);
            this.LblTID.TabIndex = 16;
            this.LblTID.Text = "Cliente";
            // 
            // BtnAddCliente
            // 
            this.BtnAddCliente.BackColor = System.Drawing.Color.DarkGray;
            this.BtnAddCliente.BackgroundImage = global::ProjetoAutoeças4Semestre.Properties.Resources.cara;
            this.BtnAddCliente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnAddCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAddCliente.Location = new System.Drawing.Point(118, 63);
            this.BtnAddCliente.Name = "BtnAddCliente";
            this.BtnAddCliente.Size = new System.Drawing.Size(36, 30);
            this.BtnAddCliente.TabIndex = 26;
            this.BtnAddCliente.UseVisualStyleBackColor = false;
            this.BtnAddCliente.Click += new System.EventHandler(this.BtnAddCliente_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkGray;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.lblData);
            this.panel1.Controls.Add(this.lblNCliente);
            this.panel1.Controls.Add(this.lbItens);
            this.panel1.Controls.Add(this.lblTCliente);
            this.panel1.Controls.Add(this.lblTData);
            this.panel1.Controls.Add(this.LblTItens);
            this.panel1.Location = new System.Drawing.Point(12, 116);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(776, 330);
            this.panel1.TabIndex = 27;
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.BackColor = System.Drawing.Color.Transparent;
            this.lblData.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblData.Location = new System.Drawing.Point(484, 10);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(0, 37);
            this.lblData.TabIndex = 24;
            // 
            // lblNCliente
            // 
            this.lblNCliente.AutoSize = true;
            this.lblNCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblNCliente.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNCliente.Location = new System.Drawing.Point(122, 10);
            this.lblNCliente.Name = "lblNCliente";
            this.lblNCliente.Size = new System.Drawing.Size(0, 37);
            this.lblNCliente.TabIndex = 23;
            // 
            // lbItens
            // 
            this.lbItens.BackColor = System.Drawing.Color.DarkGray;
            this.lbItens.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbItens.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbItens.FormattingEnabled = true;
            this.lbItens.ItemHeight = 25;
            this.lbItens.Location = new System.Drawing.Point(0, 101);
            this.lbItens.Name = "lbItens";
            this.lbItens.Size = new System.Drawing.Size(776, 229);
            this.lbItens.TabIndex = 22;
            // 
            // lblTCliente
            // 
            this.lblTCliente.AutoSize = true;
            this.lblTCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblTCliente.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTCliente.Location = new System.Drawing.Point(3, 10);
            this.lblTCliente.Name = "lblTCliente";
            this.lblTCliente.Size = new System.Drawing.Size(113, 37);
            this.lblTCliente.TabIndex = 21;
            this.lblTCliente.Text = "Cliente :";
            // 
            // lblTData
            // 
            this.lblTData.AutoSize = true;
            this.lblTData.BackColor = System.Drawing.Color.Transparent;
            this.lblTData.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTData.Location = new System.Drawing.Point(395, 10);
            this.lblTData.Name = "lblTData";
            this.lblTData.Size = new System.Drawing.Size(86, 37);
            this.lblTData.TabIndex = 20;
            this.lblTData.Text = "Data :";
            // 
            // LblTItens
            // 
            this.LblTItens.AutoSize = true;
            this.LblTItens.BackColor = System.Drawing.Color.Transparent;
            this.LblTItens.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTItens.Location = new System.Drawing.Point(3, 61);
            this.LblTItens.Name = "LblTItens";
            this.LblTItens.Size = new System.Drawing.Size(80, 37);
            this.LblTItens.TabIndex = 19;
            this.LblTItens.Text = "Itens ";
            // 
            // btnFinalizar
            // 
            this.btnFinalizar.BackColor = System.Drawing.Color.DarkGray;
            this.btnFinalizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFinalizar.Location = new System.Drawing.Point(666, 462);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size = new System.Drawing.Size(122, 50);
            this.btnFinalizar.TabIndex = 28;
            this.btnFinalizar.Text = "Finalizar";
            this.btnFinalizar.UseVisualStyleBackColor = false;
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);
            // 
            // lblValorTotal
            // 
            this.lblValorTotal.AutoSize = true;
            this.lblValorTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblValorTotal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorTotal.Location = new System.Drawing.Point(301, 471);
            this.lblValorTotal.Name = "lblValorTotal";
            this.lblValorTotal.Size = new System.Drawing.Size(155, 37);
            this.lblValorTotal.TabIndex = 29;
            this.lblValorTotal.Text = "Valor Total :";
            // 
            // LblValor
            // 
            this.LblValor.AutoSize = true;
            this.LblValor.BackColor = System.Drawing.Color.Transparent;
            this.LblValor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblValor.Location = new System.Drawing.Point(462, 471);
            this.LblValor.Name = "LblValor";
            this.LblValor.Size = new System.Drawing.Size(68, 37);
            this.LblValor.TabIndex = 30;
            this.LblValor.Text = "0,00";
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.DarkGray;
            this.btnAddItem.BackgroundImage = global::ProjetoAutoeças4Semestre.Properties.Resources.automotivo;
            this.btnAddItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddItem.Location = new System.Drawing.Point(346, 63);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(36, 30);
            this.btnAddItem.TabIndex = 33;
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // TxtPesquisar2
            // 
            this.TxtPesquisar2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtPesquisar2.Location = new System.Drawing.Point(247, 63);
            this.TxtPesquisar2.Name = "TxtPesquisar2";
            this.TxtPesquisar2.Size = new System.Drawing.Size(95, 30);
            this.TxtPesquisar2.TabIndex = 32;
            // 
            // lblTIDProduto
            // 
            this.lblTIDProduto.AutoSize = true;
            this.lblTIDProduto.BackColor = System.Drawing.Color.Transparent;
            this.lblTIDProduto.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTIDProduto.Location = new System.Drawing.Point(240, 23);
            this.lblTIDProduto.Name = "lblTIDProduto";
            this.lblTIDProduto.Size = new System.Drawing.Size(113, 37);
            this.lblTIDProduto.TabIndex = 31;
            this.lblTIDProduto.Text = "Produto";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkGray;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(398, 53);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(95, 50);
            this.button1.TabIndex = 34;
            this.button1.Text = "Limpar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProjetoAutoeças4Semestre.Properties.Resources.gradient4;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 524);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.TxtPesquisar2);
            this.Controls.Add(this.lblTIDProduto);
            this.Controls.Add(this.LblValor);
            this.Controls.Add(this.lblValorTotal);
            this.Controls.Add(this.btnFinalizar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BtnAddCliente);
            this.Controls.Add(this.TxtPesquisar1);
            this.Controls.Add(this.LblTID);
            this.DoubleBuffered = true;
            this.Name = "FormPedido";
            this.Text = "FormPedido";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TxtPesquisar1;
        private System.Windows.Forms.Label LblTID;
        private System.Windows.Forms.Button BtnAddCliente;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTCliente;
        private System.Windows.Forms.Label lblTData;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.Label lblValorTotal;
        private System.Windows.Forms.Label LblValor;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.TextBox TxtPesquisar2;
        private System.Windows.Forms.Label lblTIDProduto;
        private System.Windows.Forms.ListBox lbItens;
        private System.Windows.Forms.Label LblTItens;
        private System.Windows.Forms.Label lblNCliente;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Button button1;
    }
}