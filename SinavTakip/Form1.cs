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
    public partial class Form1 : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-RNELQQI\\SQL2025;Initial Catalog=SinavTakipSistemi;Integrated Security=True;TrustServerCertificate=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * From TBLKULLANICILAR where KULLANICIADI=@p1 and SIFRE=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", textBox1.Text);
            komut.Parameters.AddWithValue("@p2", textBox2.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                string rol = dr["ROL"].ToString();
                string id = dr["KULLANICIID"].ToString();
                if (rol=="Ogrenci")
                {
                    frmOgrenci frm = new frmOgrenci();
                    frm.ogrenciId = id;
                    frm.Show();
                }
                else
                {
                    frmOgretmen frm2= new frmOgretmen();
                    frm2.Show();

                }
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");

            }
            baglanti.Close();
        }
    }
}
