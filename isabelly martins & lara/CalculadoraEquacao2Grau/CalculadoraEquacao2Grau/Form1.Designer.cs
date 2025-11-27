namespace CalculadoraEquacao2Grau
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            txtA = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            panel1 = new Panel();
            listHistorico = new ListBox();
            btnHistorico = new Button();
            btnLimpar = new Button();
            btnCalcular = new Button();
            txtX2 = new TextBox();
            label10 = new Label();
            txtX1 = new TextBox();
            label9 = new Label();
            txtDelta = new TextBox();
            label8 = new Label();
            pictureBox1 = new PictureBox();
            btnMenos = new Button();
            btn0 = new Button();
            btnX = new Button();
            txtB = new TextBox();
            txtC = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackgroundImage = Properties.Resources.matematica;
            flowLayoutPanel1.BackgroundImageLayout = ImageLayout.Stretch;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(436, 83);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(67, 86);
            label1.Name = "label1";
            label1.Size = new Size(282, 41);
            label1.TabIndex = 1;
            label1.Text = "Equação do 2º Grau";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 23F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(0, 145);
            label2.Name = "label2";
            label2.Size = new Size(423, 42);
            label2.TabIndex = 3;
            label2.Text = "(       ) x² + (       ) x + (       ) = 0";
            // 
            // txtA
            // 
            txtA.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            txtA.Location = new Point(21, 153);
            txtA.Multiline = true;
            txtA.Name = "txtA";
            txtA.ReadOnly = true;
            txtA.Size = new Size(47, 32);
            txtA.TabIndex = 7;
            txtA.TextAlign = HorizontalAlignment.Center;
            txtA.Enter += Campo_Enter;
            // 
            // btn7
            // 
            btn7.BackColor = Color.Moccasin;
            btn7.FlatStyle = FlatStyle.Popup;
            btn7.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn7.Location = new Point(21, 200);
            btn7.Name = "btn7";
            btn7.Size = new Size(112, 59);
            btn7.TabIndex = 12;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += Numero_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.Moccasin;
            btn8.FlatStyle = FlatStyle.Popup;
            btn8.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn8.Location = new Point(151, 200);
            btn8.Name = "btn8";
            btn8.Size = new Size(112, 59);
            btn8.TabIndex = 13;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += Numero_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.Moccasin;
            btn9.FlatStyle = FlatStyle.Popup;
            btn9.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn9.Location = new Point(283, 200);
            btn9.Name = "btn9";
            btn9.Size = new Size(112, 59);
            btn9.TabIndex = 14;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += Numero_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.Moccasin;
            btn6.FlatStyle = FlatStyle.Popup;
            btn6.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn6.Location = new Point(283, 264);
            btn6.Name = "btn6";
            btn6.Size = new Size(112, 59);
            btn6.TabIndex = 17;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += Numero_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.Moccasin;
            btn5.FlatStyle = FlatStyle.Popup;
            btn5.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn5.Location = new Point(151, 264);
            btn5.Name = "btn5";
            btn5.Size = new Size(112, 59);
            btn5.TabIndex = 16;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += Numero_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.Moccasin;
            btn4.FlatStyle = FlatStyle.Popup;
            btn4.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn4.Location = new Point(21, 264);
            btn4.Name = "btn4";
            btn4.Size = new Size(112, 59);
            btn4.TabIndex = 15;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += Numero_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.Moccasin;
            btn3.FlatStyle = FlatStyle.Popup;
            btn3.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn3.Location = new Point(283, 328);
            btn3.Name = "btn3";
            btn3.Size = new Size(112, 59);
            btn3.TabIndex = 20;
            btn3.Text = "3\r\n";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += Numero_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.Moccasin;
            btn2.FlatStyle = FlatStyle.Popup;
            btn2.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn2.Location = new Point(151, 328);
            btn2.Name = "btn2";
            btn2.Size = new Size(112, 59);
            btn2.TabIndex = 19;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += Numero_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.Moccasin;
            btn1.FlatStyle = FlatStyle.Popup;
            btn1.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn1.Location = new Point(21, 328);
            btn1.Name = "btn1";
            btn1.Size = new Size(112, 59);
            btn1.TabIndex = 18;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += Numero_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(listHistorico);
            panel1.Controls.Add(btnHistorico);
            panel1.Controls.Add(btnLimpar);
            panel1.Controls.Add(btnCalcular);
            panel1.Controls.Add(txtX2);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(txtX1);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(txtDelta);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(21, 467);
            panel1.Name = "panel1";
            panel1.Size = new Size(374, 389);
            panel1.TabIndex = 21;
            // 
            // listHistorico
            // 
            listHistorico.FormattingEnabled = true;
            listHistorico.ItemHeight = 15;
            listHistorico.Location = new Point(19, 222);
            listHistorico.Name = "listHistorico";
            listHistorico.Size = new Size(341, 154);
            listHistorico.TabIndex = 27;
            // 
            // btnHistorico
            // 
            btnHistorico.BackColor = Color.Moccasin;
            btnHistorico.FlatStyle = FlatStyle.Popup;
            btnHistorico.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            btnHistorico.Location = new Point(19, 183);
            btnHistorico.Name = "btnHistorico";
            btnHistorico.Size = new Size(341, 33);
            btnHistorico.TabIndex = 27;
            btnHistorico.Text = "Ver Histórico do Cálculo";
            btnHistorico.UseVisualStyleBackColor = false;
            btnHistorico.Click += Numero_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.Moccasin;
            btnLimpar.FlatStyle = FlatStyle.Popup;
            btnLimpar.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            btnLimpar.Location = new Point(19, 144);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(341, 33);
            btnLimpar.TabIndex = 26;
            btnLimpar.Text = "LIMPAR";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += Numero_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Moccasin;
            btnCalcular.FlatStyle = FlatStyle.Popup;
            btnCalcular.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            btnCalcular.Location = new Point(19, 105);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(341, 33);
            btnCalcular.TabIndex = 25;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += Numero_Click;
            // 
            // txtX2
            // 
            txtX2.BackColor = Color.FromArgb(255, 128, 0);
            txtX2.BorderStyle = BorderStyle.None;
            txtX2.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
            txtX2.Location = new Point(265, 65);
            txtX2.Multiline = true;
            txtX2.Name = "txtX2";
            txtX2.ReadOnly = true;
            txtX2.Size = new Size(95, 34);
            txtX2.TabIndex = 6;
            txtX2.TextAlign = HorizontalAlignment.Center;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 23F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(218, 57);
            label10.Name = "label10";
            label10.Size = new Size(53, 42);
            label10.TabIndex = 5;
            label10.Text = "x'':";
            // 
            // txtX1
            // 
            txtX1.BackColor = Color.FromArgb(255, 128, 0);
            txtX1.BorderStyle = BorderStyle.None;
            txtX1.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
            txtX1.Location = new Point(121, 65);
            txtX1.Multiline = true;
            txtX1.Name = "txtX1";
            txtX1.ReadOnly = true;
            txtX1.Size = new Size(95, 34);
            txtX1.TabIndex = 4;
            txtX1.TextAlign = HorizontalAlignment.Center;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 23F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(80, 57);
            label9.Name = "label9";
            label9.Size = new Size(46, 42);
            label9.TabIndex = 3;
            label9.Text = "x':";
            // 
            // txtDelta
            // 
            txtDelta.BackColor = Color.FromArgb(255, 128, 0);
            txtDelta.BorderStyle = BorderStyle.None;
            txtDelta.Font = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Point);
            txtDelta.Location = new Point(265, 15);
            txtDelta.Multiline = true;
            txtDelta.Name = "txtDelta";
            txtDelta.ReadOnly = true;
            txtDelta.Size = new Size(95, 34);
            txtDelta.TabIndex = 2;
            txtDelta.TextAlign = HorizontalAlignment.Center;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 23F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(232, 7);
            label8.Name = "label8";
            label8.Size = new Size(39, 42);
            label8.TabIndex = 1;
            label8.Text = "=\r\n";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(183, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(43, 34);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnMenos
            // 
            btnMenos.BackColor = Color.Moccasin;
            btnMenos.FlatStyle = FlatStyle.Popup;
            btnMenos.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btnMenos.Location = new Point(283, 393);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(112, 59);
            btnMenos.TabIndex = 24;
            btnMenos.Text = "-";
            btnMenos.UseVisualStyleBackColor = false;
            btnMenos.Click += Numero_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.Moccasin;
            btn0.FlatStyle = FlatStyle.Popup;
            btn0.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btn0.Location = new Point(151, 393);
            btn0.Name = "btn0";
            btn0.Size = new Size(112, 59);
            btn0.TabIndex = 23;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += Numero_Click;
            // 
            // btnX
            // 
            btnX.BackColor = Color.Moccasin;
            btnX.FlatStyle = FlatStyle.Popup;
            btnX.Font = new Font("Segoe UI", 25F, FontStyle.Regular, GraphicsUnit.Point);
            btnX.Location = new Point(21, 393);
            btnX.Name = "btnX";
            btnX.Size = new Size(112, 59);
            btnX.TabIndex = 22;
            btnX.Text = "x";
            btnX.UseVisualStyleBackColor = false;
            btnX.Click += Numero_Click;
            // 
            // txtB
            // 
            txtB.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            txtB.Location = new Point(163, 155);
            txtB.Multiline = true;
            txtB.Name = "txtB";
            txtB.ReadOnly = true;
            txtB.Size = new Size(51, 32);
            txtB.TabIndex = 25;
            txtB.TextAlign = HorizontalAlignment.Center;
            txtB.Enter += Campo_Enter;
            // 
            // txtC
            // 
            txtC.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            txtC.Location = new Point(299, 153);
            txtC.Multiline = true;
            txtC.Name = "txtC";
            txtC.ReadOnly = true;
            txtC.Size = new Size(50, 32);
            txtC.TabIndex = 26;
            txtC.TextAlign = HorizontalAlignment.Center;
            txtC.Enter += Campo_Enter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(418, 868);
            Controls.Add(txtC);
            Controls.Add(txtB);
            Controls.Add(btnMenos);
            Controls.Add(btn0);
            Controls.Add(btnX);
            Controls.Add(panel1);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(txtA);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private Label label2;
        private TextBox txtA;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Panel panel1;
        private Button btnHistorico;
        private Button btnLimpar;
        private Button btnCalcular;
        private TextBox txtX2;
        private Label label10;
        private TextBox txtX1;
        private Label label9;
        private TextBox txtDelta;
        private Label label8;
        private PictureBox pictureBox1;
        private Button btnMenos;
        private Button btn0;
        private Button btnX;
        private TextBox txtB;
        private TextBox txtC;
        private ListBox listHistorico;
    }
}