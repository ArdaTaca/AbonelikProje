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
namespace AbonelikProje
{

    public partial class Form1 : Form
    {
        SqlConnection bgl = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=OdemeDB;Integrated Security=True;TrustServerCertificate=True");
        public Form1()
        {
            InitializeComponent();
        }
        void listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("Select * From TBLABONELER", bgl);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            //toplam 
           
            bgl.Open();
            SqlCommand komut = new SqlCommand("select isnull(sum(UCRET),0) from TBLABONELER", bgl);
            decimal toplam = Convert.ToDecimal(komut.ExecuteScalar());
            lblToplam.Text = toplam + " TL";
            bgl.Close();


        }
        private void Form1_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bgl.Open();
            SqlCommand komut = new SqlCommand("insert into TBLABONELER (AD, UCRET , ODEMEGUNU) values (@p1,@p2,@p3)", bgl);
            komut.Parameters.AddWithValue("@p1", txtAbonead.Text);
            komut.Parameters.AddWithValue("@p2", decimal.Parse(txtAy.Text));
            komut.Parameters.AddWithValue("@p3", int.Parse(txtGun.Text));
            komut.ExecuteNonQuery();
            bgl.Close();
            MessageBox.Show("Abone Eklendi..");
            listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            bgl.Open();
            SqlCommand komut = new SqlCommand("update TBLABONELER set AD=@p1, UCRET=@p2, ODEMEGUNU=@p3 where ID=@p4", bgl);
            komut.Parameters.AddWithValue("@p1", txtAbonead.Text);
            komut.Parameters.AddWithValue("@p2", decimal.Parse(txtAy.Text));
            komut.Parameters.AddWithValue("@p3", int.Parse(txtGun.Text));
            komut.Parameters.AddWithValue("@p4", dataGridView1.CurrentRow.Cells["ID"].Value);
            komut.ExecuteNonQuery();
            bgl.Close();
            MessageBox.Show("Abone Güncellendi..");
            listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bgl.Open();
            SqlCommand komut = new SqlCommand("delete from TBLABONELER where ID=@p1", bgl);
            komut.Parameters.AddWithValue("@p1", dataGridView1.CurrentRow.Cells["ID"].Value);
            komut.ExecuteNonQuery();
            bgl.Close();
            MessageBox.Show("Abone Silindi..");
            listele();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtAbonead.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtAy.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtGun.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            DateTime bugun = DateTime.Today;
            DateTime odeme = new DateTime(bugun.Year, bugun.Month, int.Parse(txtGun.Text));
            if (odeme < bugun)
            {
                odeme = odeme.AddMonths(1);
            }
            int kalan = (odeme - bugun).Days;
            lblKalan.Text = txtAbonead.Text + " ödemesine " + kalan + " gün kaldı";
        }

    }
}
