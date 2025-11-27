namespace TESTE
{
    public partial class Form1 : Form
    {
        TextBox campoSelecionado;

        public Form1()
        {
            InitializeComponent();
            ConectarEventos();
            campoSelecionado = txtA;
            SelecionarCampo(txtA);
        }

        // ================================================================
        // LIGA TODOS OS EVENTOS DOS BOTÕES E CAMPOS
        // ================================================================
        private void ConectarEventos()
        {
            // Eventos de seleção dos campos A, B e C
            txtA.Enter += Campo_Enter;
            txtB.Enter += Campo_Enter;
            txtC.Enter += Campo_Enter;

            txtA.Click += Campo_Enter;
            txtB.Click += Campo_Enter;
            txtC.Click += Campo_Enter;

            // Eventos dos botões numéricos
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

            // Botões especiais
            btnX.Click += BtnX_Click;
            btnMenos.Click += BtnMenos_Click;
            btnCalcular.Click += BtnCalcular_Click;
            btnLimpar.Click += BtnLimpar_Click;
            btnHistorico.Click += BtnHistorico_Click;
        }

        // ================================================================
        // DESTACA CAMPO SELECIONADO
        // ================================================================
        private void SelecionarCampo(TextBox campo)
        {
            txtA.BackColor = Color.White;
            txtB.BackColor = Color.White;
            txtC.BackColor = Color.White;

            campo.BackColor = Color.Yellow;
            campoSelecionado = campo;
        }

        private void Campo_Enter(object sender, EventArgs e)
        {
            SelecionarCampo((TextBox)sender);
        }

        // ================================================================
        // BOTÕES NUMÉRICOS
        // ================================================================
        private void Numero_Click(object sender, EventArgs e)
        {
            if (campoSelecionado == null)
                SelecionarCampo(txtA);

            Button btn = (Button)sender;
            campoSelecionado.Text += btn.Text;
        }

        // ================================================================
        // BOTÃO X (BACKSPACE)
        // ================================================================
        private void BtnX_Click(object sender, EventArgs e)
        {
            if (campoSelecionado == null) return;

            if (campoSelecionado.Text.Length > 0)
            {
                campoSelecionado.Text =
                    campoSelecionado.Text.Substring(0, campoSelecionado.Text.Length - 1);
            }
        }

        // ================================================================
        // BOTÃO MENOS (COLOCAR SINAL NEGATIVO)
        // ================================================================
        private void BtnMenos_Click(object sender, EventArgs e)
        {
            if (campoSelecionado == null)
                SelecionarCampo(txtA);

            if (!campoSelecionado.Text.StartsWith("-"))
                campoSelecionado.Text = "-" + campoSelecionado.Text;
        }

        // ================================================================
        // BOTÃO CALCULAR EQUAÇÃO DO 2º GRAU
        // ================================================================
        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            // Tentativa segura de converter
            if (!double.TryParse(txtA.Text, out double a) ||
                !double.TryParse(txtB.Text, out double b) ||
                !double.TryParse(txtC.Text, out double c))
            {
                MessageBox.Show("A, B ou C possuem valores inválidos!", "Erro");
                return;
            }

            if (a == 0)
            {
                MessageBox.Show("O valor de A não pode ser zero!", "Erro");
                return;
            }

            // Cálculo do Delta
            double delta = (b * b) - (4 * a * c);
            txtDelta.Text = $"Δ = {delta}";

            if (delta < 0)
            {
                txtX1.Text = "Sem raízes reais";
                txtX2.Text = "Sem raízes reais";

                listHistorico.Items.Add($"A={a}, B={b}, C={c} → Sem raízes reais (Δ = {delta})");
                return;
            }

            // Cálculo das raízes
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

            txtX1.Text = $"X' = {x1}";
            txtX2.Text = $"X'' = {x2}";

            listHistorico.Items.Add($"A={a}, B={b}, C={c} → X'={x1}, X''={x2}");
        }

        // ================================================================
        // BOTÃO LIMPAR
        // ================================================================
        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            txtA.Text = "";
            txtB.Text = "";
            txtC.Text = "";
            txtDelta.Text = "";
            txtX1.Text = "";
            txtX2.Text = "";

            SelecionarCampo(txtA);
        }

        // ================================================================
        // BOTÃO HISTÓRICO
        // ================================================================
        private void BtnHistorico_Click(object sender, EventArgs e)
        {
            if (listHistorico.Items.Count == 0)
            {
                MessageBox.Show("Nenhum cálculo realizado ainda!");
                return;
            }

            string texto = "";
            foreach (string item in listHistorico.Items)
                texto += item + "\n";

            MessageBox.Show(texto, "Histórico de Cálculos");
        }
    }
}