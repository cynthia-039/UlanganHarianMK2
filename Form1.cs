using System;
using System.Windows.Forms;

namespace TebakAngka
{
    public partial class Form1 : Form
    {
        private int angkaRahasia;
        private Random random = new Random();

        // Variabel baru untuk skor
        private int skorPengguna = 0;
        private int skorKomputer = 0;

        public Form1()
        {
            InitializeComponent();
            MulaiPermainanBaru();
        }

        private void MulaiPermainanBaru()
        {
            angkaRahasia = random.Next(1, 6);
            txtTebakan.Text = "";
            labelHasil.Text = "Permainan baru dimulai! Tebak angka.";
        }

        private void btnTebak_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtTebakan.Text, out int tebakanPemain))
            {
                if (tebakanPemain >= 1 && tebakanPemain <= 10)
                {
                    if (tebakanPemain == angkaRahasia)
                    {
                        // Jika tebakan benar, skor pengguna bertambah
                        skorPengguna++;
                        labelSkorPengguna.Text = $"Skor Anda: {skorPengguna}";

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
                        // Jika tebakan salah, skor komputer bertambah
                        skorKomputer++;
                        labelSkorKomputer.Text = $"Skor Komputer: {skorKomputer}";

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
                    labelHasil.Text = "Tolong masukkan angka antara 1 sampai 5.";
                }
            }
            else
            {
                labelHasil.Text = "Input tidak valid. Silakan masukkan angka.";
            }
        }
        private void txtTebakan_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelSkorPengguna_Click(object sender, EventArgs e)
        {

        }

        private void labelSkorKomputer_Click(object sender, EventArgs e)
        {

        }
    }
}