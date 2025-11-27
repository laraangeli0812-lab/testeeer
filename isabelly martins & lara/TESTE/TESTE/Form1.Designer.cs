namespace TESTE
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;

        private System.Windows.Forms.TextBox txtDelta;
        private System.Windows.Forms.TextBox txtX1;
        private System.Windows.Forms.TextBox txtX2;

        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;

        private System.Windows.Forms.Button btnX;
        private System.Windows.Forms.Button btnMenos;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnHistorico;

        private System.Windows.Forms.ListBox listHistorico;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();

            this.txtDelta = new System.Windows.Forms.TextBox();
            this.txtX1 = new System.Windows.Forms.TextBox();
            this.txtX2 = new System.Windows.Forms.TextBox();

            this.btn0 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();

            this.btnX = new System.Windows.Forms.Button();
            this.btnMenos = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnHistorico = new System.Windows.Forms.Button();

            this.listHistorico = new System.Windows.Forms.ListBox();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            // ================================
            // FORM
            // ================================
            this.BackColor = System.Drawing.Color.Orange;
            this.ClientSize = new System.Drawing.Size(430, 650);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Equação do 2º Grau";

            // ================================
            // IMAGEM TOPO
            // ================================
            this.pictureBox1.Location = new System.Drawing.Point(10, 10);
            this.pictureBox1.Size = new System.Drawing.Size(410, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.Image = System.Drawing.Image.FromFile("matematica.png");

            // ================================
            // TEXTBOX A, B, C
            // ================================
            this.txtA.Location = new System.Drawing.Point(30, 120);
            this.txtA.Size = new System.Drawing.Size(100, 25);

            this.txtB.Location = new System.Drawing.Point(160, 120);
            this.txtB.Size = new System.Drawing.Size(100, 25);

            this.txtC.Location = new System.Drawing.Point(290, 120);
            this.txtC.Size = new System.Drawing.Size(100, 25);

            // ================================
            // TEXTOS DELTA, X1, X2
            // ================================
            this.txtDelta.Location = new System.Drawing.Point(30, 170);
            this.txtDelta.Size = new System.Drawing.Size(360, 25);
            this.txtDelta.ReadOnly = true;

            this.txtX1.Location = new System.Drawing.Point(30, 210);
            this.txtX1.Size = new System.Drawing.Size(360, 25);
            this.txtX1.ReadOnly = true;

            this.txtX2.Location = new System.Drawing.Point(30, 250);
            this.txtX2.Size = new System.Drawing.Size(360, 25);
            this.txtX2.ReadOnly = true;

            // ================================
            // TECLADO NUMÉRICO (3x4)
            // ================================
            int bx = 30, by = 290, esp = 70;

            this.btn1.Text = "1";
            this.btn1.Location = new System.Drawing.Point(bx, by);
            this.btn1.Size = new System.Drawing.Size(60, 50);

            this.btn2.Text = "2";
            this.btn2.Location = new System.Drawing.Point(bx + esp, by);
            this.btn2.Size = new System.Drawing.Size(60, 50);

            this.btn3.Text = "3";
            this.btn3.Location = new System.Drawing.Point(bx + esp * 2, by);
            this.btn3.Size = new System.Drawing.Size(60, 50);

            this.btn4.Text = "4";
            this.btn4.Location = new System.Drawing.Point(bx, by + 60);
            this.btn4.Size = new System.Drawing.Size(60, 50);

            this.btn5.Text = "5";
            this.btn5.Location = new System.Drawing.Point(bx + esp, by + 60);
            this.btn5.Size = new System.Drawing.Size(60, 50);

            this.btn6.Text = "6";
            this.btn6.Location = new System.Drawing.Point(bx + esp * 2, by + 60);
            this.btn6.Size = new System.Drawing.Size(60, 50);

            this.btn7.Text = "7";
            this.btn7.Location = new System.Drawing.Point(bx, by + 120);
            this.btn7.Size = new System.Drawing.Size(60, 50);

            this.btn8.Text = "8";
            this.btn8.Location = new System.Drawing.Point(bx + esp, by + 120);
            this.btn8.Size = new System.Drawing.Size(60, 50);

            this.btn9.Text = "9";
            this.btn9.Location = new System.Drawing.Point(bx + esp * 2, by + 120);
            this.btn9.Size = new System.Drawing.Size(60, 50);

            this.btn0.Text = "0";
            this.btn0.Location = new System.Drawing.Point(bx + esp, by + 180);
            this.btn0.Size = new System.Drawing.Size(60, 50);

            // X e -
            this.btnX.Text = "X";
            this.btnX.Location = new System.Drawing.Point(bx, by + 180);
            this.btnX.Size = new System.Drawing.Size(60, 50);

            this.btnMenos.Text = "-";
            this.btnMenos.Location = new System.Drawing.Point(bx + esp * 2, by + 180);
            this.btnMenos.Size = new System.Drawing.Size(60, 50);

            // ================================
            // BOTÕES CALCULAR / LIMPAR / HISTÓRICO
            // ================================
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.Location = new System.Drawing.Point(30, 470);
            this.btnCalcular.Size = new System.Drawing.Size(360, 40);

            this.btnLimpar.Text = "LIMPAR";
            this.btnLimpar.Location = new System.Drawing.Point(30, 520);
            this.btnLimpar.Size = new System.Drawing.Size(360, 40);

            this.btnHistorico.Text = "VER HISTÓRICO";
            this.btnHistorico.Location = new System.Drawing.Point(30, 570);
            this.btnHistorico.Size = new System.Drawing.Size(360, 40);

            // ================================
            // LISTBOX HISTÓRICO
            // ================================
            this.listHistorico.Location = new System.Drawing.Point(30, 620);
            this.listHistorico.Size = new System.Drawing.Size(360, 100);

            // ================================
            // ADICIONA CONTROLES AO FORM
            // ================================
            this.Controls.Add(this.pictureBox1);

            this.Controls.Add(this.txtA);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtC);

            this.Controls.Add(this.txtDelta);
            this.Controls.Add(this.txtX1);
            this.Controls.Add(this.txtX2);

            this.Controls.Add(this.btn0);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn9);

            this.Controls.Add(this.btnX);
            this.Controls.Add(this.btnMenos);

            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnHistorico);

            this.Controls.Add(this.listHistorico);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}