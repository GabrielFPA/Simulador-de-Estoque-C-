namespace InventoryApp
{
    partial class Estoque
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
            listProducts = new ListView();
            IDcolum = new ColumnHeader();
            Namecolum = new ColumnHeader();
            Qtdcolum = new ColumnHeader();
            bttnRemove = new Button();
            bttnMenos = new Button();
            btnnMais = new Button();
            txtQtd = new TextBox();
            bttnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            bttnOk = new Button();
            SuspendLayout();
            // 
            // listProducts
            // 
            listProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listProducts.Columns.AddRange(new ColumnHeader[] { IDcolum, Namecolum, Qtdcolum });
            listProducts.Location = new Point(12, 42);
            listProducts.Name = "listProducts";
            listProducts.Size = new Size(262, 210);
            listProducts.TabIndex = 2;
            listProducts.UseCompatibleStateImageBehavior = false;
            listProducts.View = View.Details;
            listProducts.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // IDcolum
            // 
            IDcolum.Text = "ID";
            IDcolum.Width = 30;
            // 
            // Namecolum
            // 
            Namecolum.Text = "Nome";
            Namecolum.Width = 140;
            // 
            // Qtdcolum
            // 
            Qtdcolum.Text = "Quantidade";
            Qtdcolum.TextAlign = HorizontalAlignment.Center;
            Qtdcolum.Width = 80;
            // 
            // bttnRemove
            // 
            bttnRemove.Anchor = AnchorStyles.Right;
            bttnRemove.Location = new Point(295, 91);
            bttnRemove.Name = "bttnRemove";
            bttnRemove.Size = new Size(173, 23);
            bttnRemove.TabIndex = 6;
            bttnRemove.Text = "Remover";
            bttnRemove.UseVisualStyleBackColor = true;
            bttnRemove.Click += bttnRemove_Click;
            // 
            // bttnMenos
            // 
            bttnMenos.Anchor = AnchorStyles.Right;
            bttnMenos.Location = new Point(295, 62);
            bttnMenos.Name = "bttnMenos";
            bttnMenos.Size = new Size(52, 23);
            bttnMenos.TabIndex = 3;
            bttnMenos.Text = "-";
            bttnMenos.UseVisualStyleBackColor = true;
            bttnMenos.Click += bttnMenos_Click;
            // 
            // btnnMais
            // 
            btnnMais.Anchor = AnchorStyles.Right;
            btnnMais.Location = new Point(416, 62);
            btnnMais.Name = "btnnMais";
            btnnMais.Size = new Size(52, 23);
            btnnMais.TabIndex = 5;
            btnnMais.Text = "+";
            btnnMais.UseVisualStyleBackColor = true;
            btnnMais.Click += btnnMais_Click;
            // 
            // txtQtd
            // 
            txtQtd.Anchor = AnchorStyles.Right;
            txtQtd.Location = new Point(360, 62);
            txtQtd.Name = "txtQtd";
            txtQtd.Size = new Size(45, 23);
            txtQtd.TabIndex = 4;
            txtQtd.TextAlign = HorizontalAlignment.Center;
            txtQtd.TextChanged += txtQtd_TextChanged;
            // 
            // bttnSave
            // 
            bttnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            bttnSave.Location = new Point(295, 229);
            bttnSave.Name = "bttnSave";
            bttnSave.Size = new Size(84, 23);
            bttnSave.TabIndex = 7;
            bttnSave.Text = "Salvar";
            bttnSave.UseVisualStyleBackColor = true;
            bttnSave.Click += bttnSave_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(295, 43);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 1;
            label1.Text = "Quantidade:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 16);
            label2.Name = "label2";
            label2.Size = new Size(138, 17);
            label2.TabIndex = 0;
            label2.Text = "Produtos Registrados:";
            // 
            // bttnOk
            // 
            bttnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            bttnOk.Location = new Point(384, 229);
            bttnOk.Name = "bttnOk";
            bttnOk.Size = new Size(84, 23);
            bttnOk.TabIndex = 8;
            bttnOk.Text = "Fechar";
            bttnOk.UseVisualStyleBackColor = true;
            bttnOk.Click += bttnOk_Click;
            // 
            // Estoque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 291);
            Controls.Add(bttnOk);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(bttnSave);
            Controls.Add(txtQtd);
            Controls.Add(btnnMais);
            Controls.Add(bttnMenos);
            Controls.Add(bttnRemove);
            Controls.Add(listProducts);
            MinimumSize = new Size(515, 330);
            Name = "Estoque";
            Text = "Estoque";
            Load += Estoque_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listProducts;
        private Button bttnRemove;
        private Button bttnMenos;
        private Button btnnMais;
        private TextBox txtQtd;
        private Button bttnSave;
        private Label label1;
        private ColumnHeader IDcolum;
        private ColumnHeader Namecolum;
        private ColumnHeader Qtdcolum;
        private Label label2;
        private Button bttnOk;
    }
}