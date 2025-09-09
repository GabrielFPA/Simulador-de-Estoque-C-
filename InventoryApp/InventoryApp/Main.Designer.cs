namespace InventoryApp
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BttnAdd = new Button();
            bttnConsult = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtBoxId = new TextBox();
            txtBoxName = new TextBox();
            txtBoxQtd = new TextBox();
            label4 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // BttnAdd
            // 
            BttnAdd.AccessibleRole = AccessibleRole.None;
            BttnAdd.Anchor = AnchorStyles.Right;
            BttnAdd.Location = new Point(291, 142);
            BttnAdd.Name = "BttnAdd";
            BttnAdd.Size = new Size(100, 25);
            BttnAdd.TabIndex = 6;
            BttnAdd.Text = "Adicionar";
            BttnAdd.UseVisualStyleBackColor = true;
            BttnAdd.Click += bttnAdd_Click;
            // 
            // bttnConsult
            // 
            bttnConsult.AccessibleRole = AccessibleRole.None;
            bttnConsult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            bttnConsult.Location = new Point(107, 196);
            bttnConsult.Name = "bttnConsult";
            bttnConsult.Size = new Size(284, 25);
            bttnConsult.TabIndex = 7;
            bttnConsult.Text = "Consultar Estoque";
            bttnConsult.UseVisualStyleBackColor = true;
            bttnConsult.Click += bttnConsult_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(107, 128);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 1;
            label1.Text = "ID:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(105, 81);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 0;
            label2.Text = "NOME:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(177, 128);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 2;
            label3.Text = "QUANTIDADE:";
            label3.Click += label3_Click;
            // 
            // txtBoxId
            // 
            txtBoxId.Anchor = AnchorStyles.Left;
            txtBoxId.Location = new Point(107, 145);
            txtBoxId.Name = "txtBoxId";
            txtBoxId.Size = new Size(57, 23);
            txtBoxId.TabIndex = 4;
            txtBoxId.TextChanged += textBox1_TextChanged;
            // 
            // txtBoxName
            // 
            txtBoxName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtBoxName.Location = new Point(107, 99);
            txtBoxName.Name = "txtBoxName";
            txtBoxName.Size = new Size(284, 23);
            txtBoxName.TabIndex = 3;
            txtBoxName.TextChanged += textBox2_TextChanged;
            // 
            // txtBoxQtd
            // 
            txtBoxQtd.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtBoxQtd.Location = new Point(177, 145);
            txtBoxQtd.Name = "txtBoxQtd";
            txtBoxQtd.Size = new Size(96, 23);
            txtBoxQtd.TabIndex = 5;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.FlatStyle = FlatStyle.Popup;
            label4.Font = new Font("Britannic Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(11, 0);
            label4.Name = "label4";
            label4.Size = new Size(497, 57);
            label4.TabIndex = 0;
            label4.Text = "CADASTRO DE PRODUTO";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top;
            flowLayoutPanel1.Controls.Add(label4);
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(-6, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(511, 63);
            flowLayoutPanel1.TabIndex = 10;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 271);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(txtBoxQtd);
            Controls.Add(txtBoxName);
            Controls.Add(txtBoxId);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(bttnConsult);
            Controls.Add(BttnAdd);
            MinimumSize = new Size(515, 310);
            Name = "Main";
            Text = "Main";
            Load += Form1_Load;
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BttnAdd;
        private Button bttnConsult;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtBoxId;
        private TextBox txtBoxName;
        private TextBox txtBoxQtd;
        private Label label4;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
