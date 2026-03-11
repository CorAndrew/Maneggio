namespace Maneggio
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
            panel1 = new Panel();
            btnModifica = new Button();
            btnElimina = new Button();
            btnCerca = new Button();
            btnSalva = new Button();
            listBox1 = new ListBox();
            label4 = new Label();
            label3 = new Label();
            txtAnno = new TextBox();
            radioSesso2 = new RadioButton();
            radioSesso = new RadioButton();
            label2 = new Label();
            txtRazza = new TextBox();
            label1 = new Label();
            txtNome = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Pink;
            panel1.Controls.Add(btnModifica);
            panel1.Controls.Add(btnElimina);
            panel1.Controls.Add(btnCerca);
            panel1.Controls.Add(btnSalva);
            panel1.Controls.Add(listBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtAnno);
            panel1.Controls.Add(radioSesso2);
            panel1.Controls.Add(radioSesso);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtRazza);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtNome);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 426);
            panel1.TabIndex = 0;
            // 
            // btnModifica
            // 
            btnModifica.Location = new Point(19, 373);
            btnModifica.Name = "btnModifica";
            btnModifica.Size = new Size(136, 41);
            btnModifica.TabIndex = 13;
            btnModifica.Text = "Modifica";
            btnModifica.UseVisualStyleBackColor = true;
            btnModifica.Click += btnModifica_Click;
            // 
            // btnElimina
            // 
            btnElimina.Location = new Point(225, 373);
            btnElimina.Name = "btnElimina";
            btnElimina.Size = new Size(136, 41);
            btnElimina.TabIndex = 12;
            btnElimina.Text = "Elimina";
            btnElimina.UseVisualStyleBackColor = true;
            btnElimina.Click += btnElimina_Click;
            // 
            // btnCerca
            // 
            btnCerca.Location = new Point(439, 373);
            btnCerca.Name = "btnCerca";
            btnCerca.Size = new Size(136, 41);
            btnCerca.TabIndex = 11;
            btnCerca.Text = "Cerca";
            btnCerca.UseVisualStyleBackColor = true;
            btnCerca.Click += btnCerca_Click;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(626, 373);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(136, 41);
            btnSalva.TabIndex = 10;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(19, 50);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(743, 304);
            listBox1.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(726, 9);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 8;
            label4.Text = "Sesso";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(540, 6);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 7;
            label3.Text = "Anno di nascita";
            // 
            // txtAnno
            // 
            txtAnno.Location = new Point(439, 3);
            txtAnno.Name = "txtAnno";
            txtAnno.Size = new Size(95, 23);
            txtAnno.TabIndex = 6;
            txtAnno.KeyDown += txtAnno_KeyDown;
            // 
            // radioSesso2
            // 
            radioSesso2.AutoSize = true;
            radioSesso2.Location = new Point(689, 6);
            radioSesso2.Name = "radioSesso2";
            radioSesso2.Size = new Size(31, 19);
            radioSesso2.TabIndex = 5;
            radioSesso2.TabStop = true;
            radioSesso2.Text = "F";
            radioSesso2.UseVisualStyleBackColor = true;
            // 
            // radioSesso
            // 
            radioSesso.AutoSize = true;
            radioSesso.Location = new Point(647, 7);
            radioSesso.Name = "radioSesso";
            radioSesso.Size = new Size(36, 19);
            radioSesso.TabIndex = 4;
            radioSesso.TabStop = true;
            radioSesso.Text = "M";
            radioSesso.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(362, 6);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 3;
            label2.Text = "Razza";
            // 
            // txtRazza
            // 
            txtRazza.Location = new Point(225, 3);
            txtRazza.Name = "txtRazza";
            txtRazza.Size = new Size(119, 23);
            txtRazza.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(153, 6);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 1;
            label1.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(19, 3);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(119, 23);
            txtNome.TabIndex = 0;
            txtNome.KeyPress += txtNome_KeyPress;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtNome;
        private Label label2;
        private TextBox txtRazza;
        private Label label1;
        private ListBox listBox1;
        private Label label4;
        private Label label3;
        private TextBox txtAnno;
        private RadioButton radioSesso2;
        private RadioButton radioSesso;
        private Button btnSalva;
        private Button btnModifica;
        private Button btnElimina;
        private Button btnCerca;
    }
}
