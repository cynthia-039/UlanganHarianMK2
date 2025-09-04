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
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Modern No. 20", 17.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkCyan;
            label1.Location = new Point(254, 78);
            label1.Name = "label1";
            label1.Size = new Size(296, 37);
            label1.TabIndex = 0;
            label1.Text = "Tebak Angka 1-10";
            // 
            // txtTebakan
            // 
            txtTebakan.Location = new Point(328, 171);
            txtTebakan.Name = "txtTebakan";
            txtTebakan.Size = new Size(150, 31);
            txtTebakan.TabIndex = 1;
            txtTebakan.TextChanged += txtTebakan_TextChanged;
            // 
            // btnTebak
            // 
            btnTebak.Font = new Font("Modern No. 20", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTebak.ForeColor = Color.DarkCyan;
            btnTebak.Location = new Point(282, 339);
            btnTebak.Name = "btnTebak";
            btnTebak.Size = new Size(234, 49);
            btnTebak.TabIndex = 2;
            btnTebak.Text = "Tebak Angka";
            btnTebak.UseVisualStyleBackColor = true;
            btnTebak.Click += btnTebak_Click;
            // 
            // labelHasil
            // 
            labelHasil.Font = new Font("Modern No. 20", 10.999999F);
            labelHasil.ForeColor = Color.Maroon;
            labelHasil.Location = new Point(220, 205);
            labelHasil.Name = "labelHasil";
            labelHasil.Size = new Size(363, 74);
            labelHasil.TabIndex = 3;
            labelHasil.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MintCream;
            ClientSize = new Size(800, 450);
            Controls.Add(labelHasil);
            Controls.Add(btnTebak);
            Controls.Add(txtTebakan);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTebakan;
        private Button btnTebak;
        private Label labelHasil;
    }
}
