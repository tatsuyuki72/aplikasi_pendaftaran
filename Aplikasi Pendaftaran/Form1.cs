using System.Data.Odbc;

namespace Aplikasi_Pendaftaran
{
    public partial class Form1 : Form
    {
        OdbcCommand dml;
        OdbcDataReader dr;

        public Form1()
        {
            InitializeComponent();
        }

        private void bersih();
        {
            txtNoAnggota.Text == "";
            txtNama.Text == "";
            txtTelepon.Text == "";

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ClsKoneksi ambilKoneksi = new ClsKoneksi();
            ambilKoneksi.BukaKoneksi();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}