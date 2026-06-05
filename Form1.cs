namespace KediTakip
{
    public partial class Form1 : Form
    {
        Kedi benimKedim = new Kedi("Rüzgar", "Rus Kedisi");
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;
            lblisim.Text = "Selam, ben " + benimKedim.Ad + ". "+ benimKedim.Cins+ "yim ! Miyav!";

            Günlük.Items.Add(DateTime.Now.ToShortTimeString() + " - Kediyle selamlasıldı.");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnmamaver_Click(object sender, EventArgs e)
        {
            string mesaj = benimKedim.MamaVer();
            lblSonBeslenme.Text = "Son Mama: " + benimKedim.SonMamaZamani.ToShortTimeString();
            Günlük.Items.Add(mesaj);

            if (pbaclikgöstergesi.Value < 100) pbaclikgöstergesi.Value += 10;
        }

        private void btnsuver_Click(object sender, EventArgs e)
        {
            string mesaj = benimKedim.SuVer();
            Günlük.Items.Add(mesaj);
            MessageBox.Show("Su tazelendi!");
            if (pbsugöstergesi.Value < 100) pbsugöstergesi.Value += 10;
        }

        private void btnislemkaydet_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(islemadi.Text))
            {
                benimKedim.İslemEkle(islemadi.Text);
                Günlük.Items.Add(islemadi.Text + " işlem yapildi.");
                islemadi.Clear();
                benimKedim.SonrakiKontrolTarihi = dtpKontrol.Value;
                string saglikMesaji = benimKedim.KontrolDurumuSorgula();
                MessageBox.Show("Aşı Kaydedildi!\n" + saglikMesaji);
                Günlük.Items.Add("Gelecek Kontrol: " + dtpKontrol.Value.ToShortDateString());
            }
        }

        private void Notlar_Enter(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(notekle.Text))
            {
                benimKedim.NotEkle(notekle.Text);

                Günlük.Items.Add("GÜNLÜK: " + notekle.Text);

                notekle.Clear();
                notekle.Focus();
            }
            else
            {
                MessageBox.Show("Lütfen önce bir not yazın (Örn: Bugün topla oynadı)");
            }
        }
    }
}

