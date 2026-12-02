using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinavTakip
{
    public partial class frmOgrenci : Form
    {
        public frmOgrenci()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SinavTakipSistemi;Integrated Security=True;TrustServerCertificate=True");

        public string ogrenciId;        
        DataTable dt = new DataTable(); 
        int sira = 0;                   
        int dogru = 0;
        int yanlis = 0;

        private void frmOgrenci_Load(object sender, EventArgs e)
        {
            // bütün soruları bir kere çek
            SqlDataAdapter da = new SqlDataAdapter("Select * From TBLSORULAR", baglanti);
            da.Fill(dt);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Henüz soru eklenmemiş");
                Application.Exit();
                return;
            }

            // ilk soruyu göster
            lblSoruNo.Text = "Soru 1 / " + dt.Rows.Count;
            lblSoru.Text = dt.Rows[0]["SORU"].ToString();
            rdA.Text = "A) " + dt.Rows[0]["A"].ToString();
            rdB.Text = "B) " + dt.Rows[0]["B"].ToString();
            rdC.Text = "C) " + dt.Rows[0]["C"].ToString();
            rdD.Text = "D) " + dt.Rows[0]["D"].ToString();
        }

        private void btnSonraki_Click(object sender, EventArgs e)
        {
            // hangi şık işaretli?
            string secilen = "";
            if (rdA.Checked) secilen = "A";
            if (rdB.Checked) secilen = "B";
            if (rdC.Checked) secilen = "C";
            if (rdD.Checked) secilen = "D";

            if (secilen == "")
            {
                MessageBox.Show("Bir şık seçiniz");
                return;
            }

            // doğru mu yanlış mı?
            if (secilen == dt.Rows[sira]["DOGRU"].ToString())
            {
                dogru++;
            }
            else
            {
                yanlis++;
            }

            sira++;   // sonraki soruya geç

            if (sira < dt.Rows.Count)
            {
                // sonraki soruyu göster
                lblSoruNo.Text = "Soru " + (sira + 1) + " / " + dt.Rows.Count;
                lblSoru.Text = dt.Rows[sira]["SORU"].ToString();
                rdA.Text = "A) " + dt.Rows[sira]["A"].ToString();
                rdB.Text = "B) " + dt.Rows[sira]["B"].ToString();
                rdC.Text = "C) " + dt.Rows[sira]["C"].ToString();
                rdD.Text = "D) " + dt.Rows[sira]["D"].ToString();
                rdA.Checked = false;
                rdB.Checked = false;
                rdC.Checked = false;
                rdD.Checked = false;
            }
            else
            {
                // sınav bitti
                int puan = dogru * 100 / dt.Rows.Count;

                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into TBLSONUCLAR (KULLANICIID, DOGRU, YANLIS, PUAN) values (@p1, @p2, @p3, @p4)", baglanti);
                komut.Parameters.AddWithValue("@p1", ogrenciId);
                komut.Parameters.AddWithValue("@p2", dogru);
                komut.Parameters.AddWithValue("@p3", yanlis);
                komut.Parameters.AddWithValue("@p4", puan);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Sınav bitti\nDoğru: " + dogru + "\nYanlış: " + yanlis + "\nPuan: " + puan);
                Application.Exit();
            }
        }

        // form kapanınca gizli giriş formu açık kalmasın, program kapansın
        private void frmOgrenci_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void lblSoru_Click(object sender, EventArgs e)
        {

        }
    }
}
