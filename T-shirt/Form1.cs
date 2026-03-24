using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace T_shirt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void azul_CheckedChanged(object sender, EventArgs e)
        {
            if (azul.Checked)
            {
                Cor.Text = "Azul";
                azul.ForeColor = Color.Blue;
            }
            else
            {
                Cor.Text = "";
                azul.ForeColor = Color.Black;
            }
        }

        private void verde_CheckedChanged(object sender, EventArgs e)
        {
            if (verde.Checked)
            {
                Cor.Text = "Verde";
                verde.ForeColor = Color.Green;
            }
            else
            {
                Cor.Text = "";
                verde.ForeColor = Color.Black;
            }
        }

        private void vermelha_CheckedChanged(object sender, EventArgs e)
        {
            if (vermelha.Checked)
            {
                Cor.Text = "Vermelha";
                vermelha.ForeColor = Color.Red;
            }

            else 
            {
                Cor.Text = "";
                vermelha.ForeColor = Color.Black;
            }
        }

        private void TamanhoTshirt_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Nome_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Numero_CheckedChanged(object sender, EventArgs e)
        {

        }


        private void confirmar_Click(object sender, EventArgs e)
        {

            if (TamanhoTshirt.SelectedItem != null)
            {
                Tamanho.Text = TamanhoTshirt.SelectedItem.ToString();
            }
            else
            {
                Tamanho.Text = "Nao selecionado";
            }

            if (Nome.Checked && Numero.Checked)
            {
                Extras.Text = "Nome; Número";
            }
            else if (Nome.Checked)
            {
                Extras.Text = "Nome";
            }
            else if (Numero.Checked)
            {
                Extras.Text = "Numero";
            }
            else
            {
                Extras.Text = "Sem extras";
            }

            CalcularPreco();

            string mensagem = $"Cor: {Cor.Text}\n" +
                             $"Tamanho: {Tamanho.Text}\n" +
                             $"Extras: {Extras.Text}\n" +
                             $"Preco: {Preco.Text}";

            MessageBox.Show(mensagem, "Resumo do Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CalcularPreco()
        {
            decimal precoBase = 0;

            if (TamanhoTshirt.SelectedItem != null)
            {
                switch (TamanhoTshirt.SelectedItem.ToString())
                {
                    case "S":
                        precoBase = 8;
                        break;
                    case "M":
                        precoBase = 9;
                        break;
                    case "L":
                        precoBase = 10;
                        break;
                    case "XL":
                        precoBase = 11;
                        break;
                    case "XXL":
                        precoBase = 12;
                        break;
                    default:
                        precoBase = 0;
                        break;
                }
            }

            decimal extrasPreco = 0;
            if (Nome.Checked) extrasPreco += 2;
            if (Numero.Checked) extrasPreco += 3;

            if (precoBase > 0)
            {
                Preco.Text = (precoBase + extrasPreco).ToString("C2");
            }
            else
            {
                Preco.Text = "Selecione um tamanho";
            }
        }

        private void limpar_Click(object sender, EventArgs e)
        {
            Cor.Clear();
            Tamanho.Clear();
            Extras.Clear();
            Preco.Clear();

            TamanhoTshirt.SelectedIndex = -1;

            Nome.Checked = false;
            Numero.Checked = false;

            azul.Checked = false;
            verde.Checked = false;
            vermelha.Checked = false;
        }

        private void Cor_TextChanged(object sender, EventArgs e) { }
        private void Tamanho_TextChanged(object sender, EventArgs e) { }
        private void Extras_TextChanged(object sender, EventArgs e) { }
        private void Preco_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void CorTshirt_Enter(object sender, EventArgs e) { }
    }
}