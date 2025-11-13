using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace M18F3EX2
{
    public partial class Form_Main : Form
    {
        Regex format = new Regex("[0-9][0-9](?i)H(?-i) [0-5][0-9](?i)M(?-i)");
        public Form_Main()
        {
            InitializeComponent();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {

            if (!format.IsMatch(txtDur.Text))
            {
                epTudo.SetError(txtDur, "Formato inválido! (xxH yyM)");
            }
            else if (txtLinguagem.Text == "")
            {
                epTudo.SetError(txtLinguagem, "Preenche o campo");
            }
            else if (!mtxtData.MaskCompleted)
            {
                epTudo.SetError(mtxtData, "Preenche o campo");
            }
            else if (txtProjeto.Text == "")
            {
                epTudo.SetError(txtProjeto, "Preenche o campo");
            }
            else
            {
                epTudo.SetError(txtProjeto, null);
                epTudo.SetError(mtxtData, null);
                epTudo.SetError(txtDur, null);
                epTudo.SetError(txtLinguagem, null);
                string projeto = txtProjeto.Text.ToLower();
                DataManager.Linguagens.Add(txtLinguagem.Text.ToUpper());
                DataManager.Projetos.Add(projeto);
                string item = "Projeto: " + projeto + "; " + "Linguagem: " + txtLinguagem.Text + "; " + mtxtData.Text + "; " + "Duração: " + txtDur.Text;
                lsbProjeto.Items.Add(item);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateComboBoxes();
        }

        public void UpdateComboBoxes()
        {
            foreach (var proj in DataManager.Projetos)
            {
                cbbProjetos.Items.Add(proj);
            }
            foreach (var ling in DataManager.Linguagens)
            {
                cbbLinguagens.Items.Add(ling);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (txtRemover.Text == "")
            {
                epTudo.SetError(txtRemover, "Preenche o campo");
            }
            else
            {
                int count = 0;
                epTudo.SetError(txtRemover, null);
                for (int i = 0; i < lsbProjeto.Items.Count; i++)
                {
                    if (lsbProjeto.Items[i].ToString().Split(' ')[3].Substring(0, lsbProjeto.Items[i].ToString().Split(' ')[3].Length - 1).ToUpper() == txtRemover.Text.ToUpper())
                    {
                        lsbProjeto.Items.RemoveAt(i);
                        DataManager.Projetos.Remove(lsbProjeto.Items[i].ToString().Split(' ')[1].Substring(0, lsbProjeto.Items[i].ToString().Split(' ')[1].Length - 1).ToLower());
                        count++;
                    }
                }
                txtRemover.Text = string.Empty;
                MessageBox.Show($"Quantidade de projetos removidos: {count}");
                UpdateComboBoxes();
            }
        }
    }
}
