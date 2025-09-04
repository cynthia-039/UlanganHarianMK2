using System;
using System.Windows.Forms;

namespace TebakAngka
{
    public partial class Form1 : Form
    {
        private int angkaRahasia;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            MulaiPermainanBaru(); // Panggil metode MulaiPermainanBaru
        }

        private void MulaiPermainanBaru()
        {
            angkaRahasia = random.Next(1, 11);
            txtTebakan.Text = "";
            labelHasil.Text = "Permainan baru dimulai! Tebak angka.";
        }

        private void txtTebakan_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTebak_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtTebakan.Text, out int tebakanPemain))
            {
                if (tebakanPemain >= 1 && tebakanPemain <= 10)
                {
                    if (tebakanPemain == angkaRahasia)
                    {
                        labelHasil.Text = $"Selamat! Tebakan Anda benar! Angka rahasianya adalah {angkaRahasia}.";
                        DialogResult result = MessageBox.Show("Apakah Anda ingin bermain lagi?", "Menang!", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            MulaiPermainanBaru();
                        }
                        else
                        {
                            Application.Exit();
                        }
                    }
                    else
                    {
                        labelHasil.Text = $"Maaf, tebakan Anda salah. Angka rahasia yang benar adalah {angkaRahasia}.";
                        DialogResult result = MessageBox.Show("Apakah Anda ingin mencoba lagi?", "Kalah...", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            MulaiPermainanBaru();
                        }
                        else
                        {
                            Application.Exit();
                        }
                    }
                }
                else
                {
                    labelHasil.Text = "Tolong masukkan angka antara 1 sampai 10.";
                }
            }
            else
            {
                labelHasil.Text = "Input tidak valid. Silakan masukkan angka.";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}