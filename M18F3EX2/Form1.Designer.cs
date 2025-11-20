namespace M18F3EX2
{
    partial class Form_Main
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
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabProjetos = new System.Windows.Forms.TabPage();
            this.btnInserir = new System.Windows.Forms.Button();
            this.txtDur = new System.Windows.Forms.TextBox();
            this.lblDuracao = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.mtxtData = new System.Windows.Forms.MaskedTextBox();
            this.txtLinguagem = new System.Windows.Forms.TextBox();
            this.lblLinguagem = new System.Windows.Forms.Label();
            this.txtProjeto = new System.Windows.Forms.TextBox();
            this.lblProjeto = new System.Windows.Forms.Label();
            this.lsbProjeto = new System.Windows.Forms.ListBox();
            this.tabCodigo = new System.Windows.Forms.TabPage();
            this.lblRemover = new System.Windows.Forms.Label();
            this.txtRemover = new System.Windows.Forms.TextBox();
            this.btnRemover = new System.Windows.Forms.Button();
            this.btnObter = new System.Windows.Forms.Button();
            this.lblLinguagens = new System.Windows.Forms.Label();
            this.lblProjetos = new System.Windows.Forms.Label();
            this.cbbLinguagens = new System.Windows.Forms.ComboBox();
            this.cbbProjetos = new System.Windows.Forms.ComboBox();
            this.epTudo = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabControl1.SuspendLayout();
            this.tabProjetos.SuspendLayout();
            this.tabCodigo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.epTudo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabProjetos);
            this.tabControl1.Controls.Add(this.tabCodigo);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(718, 426);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabProjetos
            // 
            this.tabProjetos.BackColor = System.Drawing.Color.Gainsboro;
            this.tabProjetos.Controls.Add(this.btnInserir);
            this.tabProjetos.Controls.Add(this.txtDur);
            this.tabProjetos.Controls.Add(this.lblDuracao);
            this.tabProjetos.Controls.Add(this.lblData);
            this.tabProjetos.Controls.Add(this.mtxtData);
            this.tabProjetos.Controls.Add(this.txtLinguagem);
            this.tabProjetos.Controls.Add(this.lblLinguagem);
            this.tabProjetos.Controls.Add(this.txtProjeto);
            this.tabProjetos.Controls.Add(this.lblProjeto);
            this.tabProjetos.Controls.Add(this.lsbProjeto);
            this.tabProjetos.Location = new System.Drawing.Point(4, 29);
            this.tabProjetos.Name = "tabProjetos";
            this.tabProjetos.Padding = new System.Windows.Forms.Padding(3);
            this.tabProjetos.Size = new System.Drawing.Size(710, 393);
            this.tabProjetos.TabIndex = 0;
            this.tabProjetos.Text = "Projetos";
            // 
            // btnInserir
            // 
            this.btnInserir.Location = new System.Drawing.Point(510, 325);
            this.btnInserir.Name = "btnInserir";
            this.btnInserir.Size = new System.Drawing.Size(157, 30);
            this.btnInserir.TabIndex = 9;
            this.btnInserir.Text = "Inserir";
            this.btnInserir.UseVisualStyleBackColor = true;
            this.btnInserir.Click += new System.EventHandler(this.btnInserir_Click);
            // 
            // txtDur
            // 
            this.txtDur.Location = new System.Drawing.Point(510, 257);
            this.txtDur.Name = "txtDur";
            this.txtDur.Size = new System.Drawing.Size(156, 26);
            this.txtDur.TabIndex = 8;
            // 
            // lblDuracao
            // 
            this.lblDuracao.AutoSize = true;
            this.lblDuracao.Location = new System.Drawing.Point(510, 234);
            this.lblDuracao.Name = "lblDuracao";
            this.lblDuracao.Size = new System.Drawing.Size(78, 20);
            this.lblDuracao.TabIndex = 7;
            this.lblDuracao.Text = "Duração:";
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(510, 163);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(50, 20);
            this.lblData.TabIndex = 6;
            this.lblData.Text = "Data:";
            // 
            // mtxtData
            // 
            this.mtxtData.Location = new System.Drawing.Point(510, 186);
            this.mtxtData.Mask = "00/00/0000";
            this.mtxtData.Name = "mtxtData";
            this.mtxtData.Size = new System.Drawing.Size(156, 26);
            this.mtxtData.TabIndex = 5;
            this.mtxtData.ValidatingType = typeof(System.DateTime);
            // 
            // txtLinguagem
            // 
            this.txtLinguagem.Location = new System.Drawing.Point(510, 114);
            this.txtLinguagem.Name = "txtLinguagem";
            this.txtLinguagem.Size = new System.Drawing.Size(156, 26);
            this.txtLinguagem.TabIndex = 4;
            // 
            // lblLinguagem
            // 
            this.lblLinguagem.AutoSize = true;
            this.lblLinguagem.Location = new System.Drawing.Point(510, 91);
            this.lblLinguagem.Name = "lblLinguagem";
            this.lblLinguagem.Size = new System.Drawing.Size(96, 20);
            this.lblLinguagem.TabIndex = 3;
            this.lblLinguagem.Text = "Linguagem:";
            // 
            // txtProjeto
            // 
            this.txtProjeto.Location = new System.Drawing.Point(510, 43);
            this.txtProjeto.Name = "txtProjeto";
            this.txtProjeto.Size = new System.Drawing.Size(156, 26);
            this.txtProjeto.TabIndex = 2;
            // 
            // lblProjeto
            // 
            this.lblProjeto.AutoSize = true;
            this.lblProjeto.Location = new System.Drawing.Point(510, 20);
            this.lblProjeto.Name = "lblProjeto";
            this.lblProjeto.Size = new System.Drawing.Size(67, 20);
            this.lblProjeto.TabIndex = 1;
            this.lblProjeto.Text = "Projeto:";
            // 
            // lsbProjeto
            // 
            this.lsbProjeto.FormattingEnabled = true;
            this.lsbProjeto.ItemHeight = 20;
            this.lsbProjeto.Location = new System.Drawing.Point(6, 6);
            this.lsbProjeto.Name = "lsbProjeto";
            this.lsbProjeto.Size = new System.Drawing.Size(481, 384);
            this.lsbProjeto.TabIndex = 0;
            // 
            // tabCodigo
            // 
            this.tabCodigo.Controls.Add(this.lblRemover);
            this.tabCodigo.Controls.Add(this.txtRemover);
            this.tabCodigo.Controls.Add(this.btnRemover);
            this.tabCodigo.Controls.Add(this.btnObter);
            this.tabCodigo.Controls.Add(this.lblLinguagens);
            this.tabCodigo.Controls.Add(this.lblProjetos);
            this.tabCodigo.Controls.Add(this.cbbLinguagens);
            this.tabCodigo.Controls.Add(this.cbbProjetos);
            this.tabCodigo.Location = new System.Drawing.Point(4, 29);
            this.tabCodigo.Name = "tabCodigo";
            this.tabCodigo.Padding = new System.Windows.Forms.Padding(3);
            this.tabCodigo.Size = new System.Drawing.Size(710, 393);
            this.tabCodigo.TabIndex = 1;
            this.tabCodigo.Text = "Codigo";
            this.tabCodigo.UseVisualStyleBackColor = true;
            // 
            // lblRemover
            // 
            this.lblRemover.AutoSize = true;
            this.lblRemover.Location = new System.Drawing.Point(175, 98);
            this.lblRemover.Name = "lblRemover";
            this.lblRemover.Size = new System.Drawing.Size(81, 20);
            this.lblRemover.TabIndex = 6;
            this.lblRemover.Text = "Remover:";
            // 
            // txtRemover
            // 
            this.txtRemover.Location = new System.Drawing.Point(179, 121);
            this.txtRemover.Name = "txtRemover";
            this.txtRemover.Size = new System.Drawing.Size(121, 26);
            this.txtRemover.TabIndex = 5;
            // 
            // btnRemover
            // 
            this.btnRemover.Location = new System.Drawing.Point(179, 162);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(121, 45);
            this.btnRemover.TabIndex = 4;
            this.btnRemover.Text = "Remover";
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // btnObter
            // 
            this.btnObter.Location = new System.Drawing.Point(23, 102);
            this.btnObter.Name = "btnObter";
            this.btnObter.Size = new System.Drawing.Size(121, 45);
            this.btnObter.TabIndex = 1;
            this.btnObter.Text = "Obter total";
            this.btnObter.UseVisualStyleBackColor = true;
            this.btnObter.Click += new System.EventHandler(this.btnObter_Click);
            // 
            // lblLinguagens
            // 
            this.lblLinguagens.AutoSize = true;
            this.lblLinguagens.Location = new System.Drawing.Point(175, 22);
            this.lblLinguagens.Name = "lblLinguagens";
            this.lblLinguagens.Size = new System.Drawing.Size(96, 20);
            this.lblLinguagens.TabIndex = 3;
            this.lblLinguagens.Text = "Linguagem:";
            // 
            // lblProjetos
            // 
            this.lblProjetos.AutoSize = true;
            this.lblProjetos.Location = new System.Drawing.Point(19, 22);
            this.lblProjetos.Name = "lblProjetos";
            this.lblProjetos.Size = new System.Drawing.Size(67, 20);
            this.lblProjetos.TabIndex = 2;
            this.lblProjetos.Text = "Projeto:";
            // 
            // cbbLinguagens
            // 
            this.cbbLinguagens.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLinguagens.FormattingEnabled = true;
            this.cbbLinguagens.Location = new System.Drawing.Point(179, 45);
            this.cbbLinguagens.Name = "cbbLinguagens";
            this.cbbLinguagens.Size = new System.Drawing.Size(121, 28);
            this.cbbLinguagens.TabIndex = 1;
            // 
            // cbbProjetos
            // 
            this.cbbProjetos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbProjetos.FormattingEnabled = true;
            this.cbbProjetos.Location = new System.Drawing.Point(23, 45);
            this.cbbProjetos.Name = "cbbProjetos";
            this.cbbProjetos.Size = new System.Drawing.Size(121, 28);
            this.cbbProjetos.TabIndex = 0;
            // 
            // epTudo
            // 
            this.epTudo.ContainerControl = this;
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(743, 450);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "Form_Main";
            this.Text = "Quatro dados de informação";
            this.tabControl1.ResumeLayout(false);
            this.tabProjetos.ResumeLayout(false);
            this.tabProjetos.PerformLayout();
            this.tabCodigo.ResumeLayout(false);
            this.tabCodigo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.epTudo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabProjetos;
        private System.Windows.Forms.TabPage tabCodigo;
        private System.Windows.Forms.ListBox lsbProjeto;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.MaskedTextBox mtxtData;
        private System.Windows.Forms.TextBox txtLinguagem;
        private System.Windows.Forms.Label lblLinguagem;
        private System.Windows.Forms.TextBox txtProjeto;
        private System.Windows.Forms.Label lblProjeto;
        private System.Windows.Forms.Button btnInserir;
        private System.Windows.Forms.TextBox txtDur;
        private System.Windows.Forms.Label lblDuracao;
        private System.Windows.Forms.ErrorProvider epTudo;
        private System.Windows.Forms.Label lblLinguagens;
        private System.Windows.Forms.Label lblProjetos;
        private System.Windows.Forms.ComboBox cbbLinguagens;
        private System.Windows.Forms.ComboBox cbbProjetos;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Button btnObter;
        private System.Windows.Forms.TextBox txtRemover;
        private System.Windows.Forms.Label lblRemover;
    }
}

