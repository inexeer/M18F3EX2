using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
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
            cbbLinguagens.Items.Clear();
            cbbProjetos.Items.Clear();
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
                List<string> itemsToRemove = new List<string>();
                foreach (var item in lsbProjeto.Items)
                {
                    string linguagem = Regex.Replace(item.ToString(), "^.*Linguagem: ", "");
                    linguagem = Regex.Replace(linguagem, ";.*$", "");
                    if (linguagem.ToUpper() == txtRemover.Text.ToUpper())
                    {
                        itemsToRemove.Add(item.ToString());
                        string projeto = Regex.Replace(item.ToString(), "Projeto: ", "");
                        projeto = Regex.Replace(projeto, ";.*$", "");
                        DataManager.Projetos.Remove(projeto.ToLower());
                    }
                }
                foreach (var item in itemsToRemove)
                {
                    lsbProjeto.Items.Remove(item);
                    count++;
                }
                txtRemover.Text = string.Empty;
                MessageBox.Show($"Quantidade de projetos removidos: {count}");
                UpdateComboBoxes();
            }
        }

        private void btnObter_Click(object sender, EventArgs e)
        {
            if (cbbLinguagens.SelectedIndex != -1)
            {
                string linguagemSelecionada = cbbLinguagens.SelectedItem.ToString();
                double durTotal = 0;
                foreach (var item in lsbProjeto.Items)
                {
                    string linguagem = Regex.Replace(item.ToString(), "^.*Linguagem: ", "");
                    linguagem = Regex.Replace(linguagem, ";.*$", "");
                    if (linguagem.ToLower() == linguagemSelecionada.ToLower())
                    {
                        string duracao = Regex.Replace(item.ToString(), "^.*Duração: ", "");
                        int horas = Convert.ToInt32(Regex.Replace(duracao, "h.*$", ""));
                        string minutos = Regex.Replace(duracao, "^.*h ", "");
                        minutos = Regex.Replace(minutos, "m.*$", "");
                        durTotal += horas * 60 + Convert.ToInt32(minutos);
                    }
                }
                string dur = String.Format("{0:f2}", durTotal / 60);
                MessageBox.Show($"Linguagem selecionada: {linguagemSelecionada}\nTotal: {dur} horas");
            }
            if (cbbProjetos.SelectedIndex != -1)
            {
                string projetoSelecionado = cbbProjetos.SelectedItem.ToString();
                double durTotal = 0;
                List<string> linguagens = new List<string>();
                foreach (var item in lsbProjeto.Items)
                {
                    string projeto = Regex.Replace(item.ToString(), "Projeto: ", "");
                    projeto = Regex.Replace(projeto, ";.*$", "");
                    if (projeto.ToLower() == projetoSelecionado.ToLower())
                    {
                        string duracao = Regex.Replace(item.ToString(), "^.*Duração: ", "");
                        int horas = Convert.ToInt32(Regex.Replace(duracao, "h.*$", ""));
                        string minutos = Regex.Replace(duracao, "^.*h ", "");
                        minutos = Regex.Replace(minutos, "m.*$", "");
                        durTotal += horas * 60 + Convert.ToInt32(minutos);
                        string linguagem = Regex.Replace(item.ToString(), "^.*Linguagem: ", "");
                        linguagem = Regex.Replace(linguagem, ";.*$", "");
                        linguagens.Add(linguagem);
                    }
                }
                string linguas = "";
                foreach (var ling in linguagens)
                {
                    linguas += ling + " ";
                }

                string dur = String.Format("{0:f2}", durTotal / 60);

                MessageBox.Show($"Projeto selecionado: {projetoSelecionado}, Duração total: {dur} horas\n" +
                    $"Linguagens: {linguas}");
            }
        }
    }
}
