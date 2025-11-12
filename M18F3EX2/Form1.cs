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
        Regex format = new Regex("[0-9][0-9]H [0-5][0-9]M");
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
        }
    }
}
