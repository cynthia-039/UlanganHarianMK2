namespace TebakAngka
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
            label1 = new Label();
            txtTebakan = new TextBox();
            btnTebak = new Button();
            labelHasil = new Label();
            labelSkorPengguna = new Label();
            labelSkorKomputer = new Label();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Modern No. 20", 17.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkCyan;
            label1.Location = new Point(128, 56);
            label1.Name = "label1";
            label1.Size = new Size(279, 37);
            label1.TabIndex = 0;
            label1.Text = "Tebak Angka 1-5";
            // 
            // txtTebakan
            // 
            txtTebakan.Location = new Point(46, 63);
            txtTebakan.Name = "txtTebakan";
            txtTebakan.Size = new Size(251, 29);
            txtTebakan.TabIndex = 1;
            txtTebakan.TextChanged += txtTebakan_TextChanged;
            // 
            // btnTebak
            // 
            btnTebak.Font = new Font("Modern No. 20", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTebak.ForeColor = Color.DarkCyan;
            btnTebak.Location = new Point(323, 57);
            btnTebak.Name = "btnTebak";
            btnTebak.Size = new Size(173, 40);
            btnTebak.TabIndex = 2;
            btnTebak.Text = "Tebak Angka";
            btnTebak.UseVisualStyleBackColor = true;
            btnTebak.Click += btnTebak_Click;
            // 
            // labelHasil
            // 
            labelHasil.Font = new Font("Modern No. 20", 10.999999F);
            labelHasil.ForeColor = Color.Maroon;
            labelHasil.ImageAlign = ContentAlignment.MiddleLeft;
            labelHasil.Location = new Point(46, 116);
            labelHasil.Name = "labelHasil";
            labelHasil.Size = new Size(363, 74);
            labelHasil.TabIndex = 3;
            labelHasil.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelSkorPengguna
            // 
            labelSkorPengguna.AutoSize = true;
            labelSkorPengguna.Font = new Font("Modern No. 20", 8.999999F, FontStyle.Bold);
            labelSkorPengguna.ForeColor = Color.DarkCyan;
            labelSkorPengguna.Location = new Point(128, 393);
            labelSkorPengguna.Name = "labelSkorPengguna";
            labelSkorPengguna.Size = new Size(114, 21);
            labelSkorPengguna.TabIndex = 4;
            labelSkorPengguna.Text = "Skor Anda: 0";
            labelSkorPengguna.Click += labelSkorPengguna_Click;
            // 
            // labelSkorKomputer
            // 
            labelSkorKomputer.AutoSize = true;
            labelSkorKomputer.Font = new Font("Modern No. 20", 8.999999F, FontStyle.Bold);
            labelSkorKomputer.ForeColor = Color.DarkCyan;
            labelSkorKomputer.Location = new Point(128, 448);
            labelSkorKomputer.Name = "labelSkorKomputer";
            labelSkorKomputer.Size = new Size(152, 21);
            labelSkorKomputer.TabIndex = 5;
            labelSkorKomputer.Text = "Skor Komputer: 0";
            labelSkorKomputer.Click += labelSkorKomputer_Click;
            // 
            // groupBox1
            // 
            groupBox1.CausesValidation = false;
            groupBox1.Controls.Add(txtTebakan);
            groupBox1.Controls.Add(btnTebak);
            groupBox1.Controls.Add(labelHasil);
            groupBox1.Font = new Font("Modern No. 20", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.DarkCyan;
            groupBox1.Location = new Point(128, 130);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(538, 224);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ayo Bermain!";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MintCream;
            ClientSize = new Size(826, 529);
            Controls.Add(groupBox1);
            Controls.Add(labelSkorKomputer);
            Controls.Add(labelSkorPengguna);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTebakan;
        private Button btnTebak;
        private Label labelHasil;
        private Label labelSkorPengguna;
        private Label labelSkorKomputer;
        private GroupBox groupBox1;
    }
}
