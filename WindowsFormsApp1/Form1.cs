using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-NK8G54C;Database=project;Integrated Security=True;");
        SqlCommand komut;
        SqlDataAdapter adaptor;
        DataSet ds = new DataSet();

        const string VarsayilanYol = "images/default.jpg";
        string resimyolu = VarsayilanYol;
        bool bayrak = false;

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            listele();
        }

        private string ResimTamYolunaCevir(string kayitliYol)
        {
            if (string.IsNullOrWhiteSpace(kayitliYol))
                kayitliYol = VarsayilanYol;

            if (Path.IsPathRooted(kayitliYol))
                return kayitliYol;

            string duzeltilmis = kayitliYol.TrimStart('\\', '/').Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(Application.StartupPath, duzeltilmis);
        }

        private void ResmiYukle(string kayitliYol)
        {
            string tamYol = ResimTamYolunaCevir(kayitliYol);
            string yedekYol = Path.Combine(Application.StartupPath, "images", "default.jpg");

            string hedefDosya = File.Exists(tamYol) ? tamYol : (File.Exists(yedekYol) ? yedekYol : null);
            if (hedefDosya == null)
            {
                pictureBox2.Image = null;
                return;
            }

            using (var fs = new FileStream(hedefDosya, FileMode.Open, FileAccess.Read))
            {
                using (var img = Image.FromStream(fs))
                {
                    pictureBox2.Image = new Bitmap(img);
                }
            }
        }

        void Temizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            pictureBox2.Image = null;
            resimyolu = VarsayilanYol;
            bayrak = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Temizle();
            listele();
        }

        void listele()
        {
            if (baglanti.State != ConnectionState.Open)
                baglanti.Open();

            adaptor = new SqlDataAdapter("SELECT * FROM dbo.kayit", baglanti);
            ds.Clear();
            adaptor.Fill(ds, "kayit");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "kayit";
            baglanti.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            textBox1.Text = row.Cells[0].Value?.ToString() ?? "";
            textBox2.Text = row.Cells[1].Value?.ToString() ?? "";
            textBox3.Text = row.Cells[2].Value?.ToString() ?? "";
            textBox4.Text = row.Cells[3].Value?.ToString() ?? "";

            resimyolu = row.Cells[4].Value?.ToString();
            if (string.IsNullOrWhiteSpace(resimyolu))
                resimyolu = VarsayilanYol;

            ResmiYukle(resimyolu);
            bayrak = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog resimac = new OpenFileDialog())
            {
                resimac.Filter = "Resim Dosyasi|*.jpg;*.bmp;*.png|Tum Dosyalar|*.*";
                if (resimac.ShowDialog() == DialogResult.OK)
                {
                    string klasor = Path.Combine(Application.StartupPath, "images");
                    Directory.CreateDirectory(klasor);

                    string uzanti = Path.GetExtension(resimac.FileName);
                    string yeniad = Guid.NewGuid().ToString() + uzanti;
                    string tamHedef = Path.Combine(klasor, yeniad);

                    File.Copy(resimac.FileName, tamHedef, overwrite: true);

                    resimyolu = "images/" + yeniad;
                    bayrak = true;
                    ResmiYukle(resimyolu);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            komut = new SqlCommand("INSERT INTO dbo.kayit(id,ad,soyad,eposta,resim) VALUES(@id,@ad,@soyad,@eposta,@resim)", baglanti);
            komut.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(textBox1.Text);
            komut.Parameters.Add("@ad", SqlDbType.VarChar, 50).Value = textBox2.Text;
            komut.Parameters.Add("@soyad", SqlDbType.VarChar, 50).Value = textBox3.Text;
            komut.Parameters.Add("@eposta", SqlDbType.VarChar, 100).Value = textBox4.Text;
            komut.Parameters.Add("@resim", SqlDbType.VarChar, 255).Value = bayrak ? resimyolu : VarsayilanYol;
            komut.ExecuteNonQuery();
            baglanti.Close();

            listele();
            Temizle();
            MessageBox.Show("Kullanici Kaydi Gerceklestirildi...");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string kaydedilecekYol = string.IsNullOrWhiteSpace(resimyolu) ? VarsayilanYol : resimyolu;

            baglanti.Open();
            komut = new SqlCommand("UPDATE dbo.kayit SET ad=@ad, soyad=@soyad, eposta=@eposta, resim=@resim WHERE id=@id", baglanti);
            komut.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(textBox1.Text);
            komut.Parameters.Add("@ad", SqlDbType.VarChar, 50).Value = textBox2.Text;
            komut.Parameters.Add("@soyad", SqlDbType.VarChar, 50).Value = textBox3.Text;
            komut.Parameters.Add("@eposta", SqlDbType.VarChar, 100).Value = textBox4.Text;
            komut.Parameters.Add("@resim", SqlDbType.VarChar, 255).Value = kaydedilecekYol;
            komut.ExecuteNonQuery();
            baglanti.Close();

            listele();
            Temizle();
            MessageBox.Show("Kullanici Kaydi Guncellendi...");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            komut = new SqlCommand("DELETE FROM dbo.kayit WHERE id=@id", baglanti);
            komut.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(textBox1.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();

            listele();
            Temizle();
            MessageBox.Show("Kullanici Kaydi Silindi...");
        }

        private void Ara_Click(object sender, EventArgs e)
        {
            string sorgu;
            if (!string.IsNullOrEmpty(textBox1.Text))
                sorgu = "SELECT * FROM dbo.kayit WHERE id='" + textBox1.Text + "'";
            else if (!string.IsNullOrEmpty(textBox2.Text))
                sorgu = "SELECT * FROM dbo.kayit WHERE ad='" + textBox2.Text + "'";
            else if (!string.IsNullOrEmpty(textBox3.Text))
                sorgu = "SELECT * FROM dbo.kayit WHERE soyad='" + textBox3.Text + "'";
            else if (!string.IsNullOrEmpty(textBox4.Text))
                sorgu = "SELECT * FROM dbo.kayit WHERE eposta='" + textBox4.Text + "'";
            else
            {
                MessageBox.Show("Arama yapabilmek için alanlardan en az birini doldurunuz...");
                return;
            }

            baglanti.Open();
            komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader okuyucu = komut.ExecuteReader();
            if (okuyucu.Read())
            {
                textBox1.Text = okuyucu["id"].ToString();
                textBox2.Text = okuyucu["ad"].ToString();
                textBox3.Text = okuyucu["soyad"].ToString();
                textBox4.Text = okuyucu["eposta"].ToString();
                resimyolu = okuyucu["resim"]?.ToString();
                ResmiYukle(resimyolu);
                okuyucu.Close();
                baglanti.Close();
                MessageBox.Show("Uye Bilgileri Listelendi");
            }
            else
            {
                okuyucu.Close();
                baglanti.Close();
                MessageBox.Show("Aranan Uye Bulunamadi");
                return;
            }

            listele();
        }
    }
}