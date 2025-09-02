namespace ReservasiApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text;
            DateTime tanggal = dtpTanggal.Value;
            int jumlah = (int)numJumlah.Value;
            string catatan = txtCatatan.Text;

            string pesan = $"Nama: {nama}\nTanggal: {tanggal.ToShortDateString()}\nJumlah: {jumlah}\nCatatan: {catatan}";
            LblHasil.Text = pesan; // tampilkan ke GroupBox hasil
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblNama_Click(object sender, EventArgs e)
        {

        }
    }
}

