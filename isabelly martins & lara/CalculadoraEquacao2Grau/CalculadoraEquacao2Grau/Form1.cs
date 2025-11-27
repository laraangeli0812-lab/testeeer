using System;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace CalculadoraEquacao2Grau
{
    public partial class Form1 : Form
    {
        TextBox campoSelecionado;
        public Form1()
        {
            InitializeComponent();
        }

        private void Campo_Enter(object sender, EventArgs e)
        {
            if (campoSelecionado != null)
                campoSelecionado.BackColor = Color.White;

            campoSelecionado = (TextBox)sender;
            campoSelecionado.BackColor = Color.Yellow;

            {
                txtA.Enter += Campo_Enter;
                txtB.Enter += Campo_Enter;
                txtC.Enter += Campo_Enter;
            }
        }


        private void Numero_Click(object sender, EventArgs e)
        {
            if (campoSelecionado != null)
            {
                Button btn = (Button)sender;
                campoSelecionado.Text += btn.Text;
            }
            {
                btn0.Click += Numero_Click;
                btn1.Click += Numero_Click;
                btn2.Click += Numero_Click;
                btn3.Click += Numero_Click;
                btn4.Click += Numero_Click;
                btn5.Click += Numero_Click;
                btn6.Click += Numero_Click;
                btn7.Click += Numero_Click;
                btn8.Click += Numero_Click;
                btn9.Click += Numero_Click;
                btnX.Click += Numero_Click;
                btnMenos.Click += Numero_Click;
                btnLimpar.Click += Numero_Click;
                btnCalcular.Click += Numero_Click;
                btnHistorico.Click += Numero_Click;
            }
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            if (campoSelecionado != null && campoSelecionado.Text.Length > 0)
            {
                campoSelecionado.Text = campoSelecionado.Text
                    .Substring(0, campoSelecionado.Text.Length - 1);
            }
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (campoSelecionado != null)
            {
                if (!campoSelecionado.Text.StartsWith("-"))
                    campoSelecionado.Text = "-" + campoSelecionado.Text;
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtDelta.Clear();
            txtX1.Clear();
            txtX2.Clear();

            txtA.BackColor = Color.White;
            txtB.BackColor = Color.White;
            txtC.BackColor = Color.White;

            campoSelecionado = null;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtA.Text == "" || txtB.Text == "" || txtC.Text == "")
            {
                MessageBox.Show("Preencha os valores de A, B e C antes de calcular!");
                return;
            }

            double a = double.Parse(txtA.Text);
            double b = double.Parse(txtB.Text);
            double c = double.Parse(txtC.Text);

            double delta = (b * b) - (4 * a * c);
            txtDelta.Text = delta.ToString();

            if (delta < 0)
            {
                txtX1.Text = "Não existe";
                txtX2.Text = "Não existe";
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                txtX1.Text = x1.ToString();
                txtX2.Text = x2.ToString();
            }

            listHistorico.Items.Add(
                $"A={a}, B={b}, C={c} | Δ={delta}, X'={txtX1.Text}, X''={txtX2.Text}"
            );
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            listHistorico.Visible = true;
        }
    }
}
