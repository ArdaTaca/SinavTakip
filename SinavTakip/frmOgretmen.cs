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

    public partial class frmOgretmen : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SinavTakipSistemi;Integrated Security=True;TrustServerCertificate=True");
        public frmOgretmen()
        {
            InitializeComponent();
        }

        private void frmOgretmen_Load(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtdogru.Text.ToUpper() != "A" && txtdogru.Text.ToUpper() !="B" && txtdogru.Text.ToUpper() != "C" && txtdogru.Text.ToUpper() != "D")
            {
                MessageBox.Show("SORU ŞIKKININ A,B,C,D OLMALI DİĞER HARFLER GEÇERLİ DEĞİLDİR");
            }
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into TBLSORULAR (SORU,A,B,C,D,DOGRU) values (@p1,@p2,@p3,@p4,@p5,@p6)",baglanti);
            komut.Parameters.AddWithValue("@p1", txtsoru.Text);
            komut.Parameters.AddWithValue("@p2", txta.Text);
            komut.Parameters.AddWithValue("@p3", txtb.Text);
            komut.Parameters.AddWithValue("@p4", txtc.Text);
            komut.Parameters.AddWithValue("@p5", txtd.Text);
            komut.Parameters.AddWithValue("@p6", txtdogru.Text.ToUpper());
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Soru Eklendi");

            SqlDataAdapter da = new SqlDataAdapter("Select * From TBLSORULAR", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("Select * From TBLSORULAR", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtsoru.Text = "";
            txta.Text = "";
            txtb.Text = "";
            txtc.Text = "";
            txtd.Text = "";
            txtdogru.Text = "";

        }
    }
}
