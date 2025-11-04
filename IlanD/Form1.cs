using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IlanD
{
    public partial class Form1 : Form
    {
        public string baglantistr = "Server=10.10.88.248;Database=dbsahibinden;User Id=ogrenci;Password=sanane";


        public Form1()  
        {
            InitializeComponent();
        }

        private void btnkaydet_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(baglantistr);

            conn.Open();

            SqlCommand kaydetcmd = new SqlCommand("spilanekle", conn);
            kaydetcmd.CommandType = CommandType.StoredProcedure;
            kaydetcmd.Connection = conn;
            kaydetcmd.Parameters.AddWithValue("@ilanbaslik",txtbaslik.Text);
            kaydetcmd.Parameters.AddWithValue("@yil",npyil.Value);
            kaydetcmd.Parameters.AddWithValue("@fiyat",npfiyat.Value);
            kaydetcmd.Parameters.AddWithValue("@ilid",cmil.SelectedValue);
            kaydetcmd.Parameters.AddWithValue("@ilceid",cmbilce.SelectedValue);
            kaydetcmd.Parameters.AddWithValue("@katid",cmbkat.SelectedValue);
            kaydetcmd.Parameters.AddWithValue("@ilantarih",dttarih.Value);

            kaydetcmd.ExecuteNonQuery();

            conn.Close();
            tazele();
        }

        public void tazele()
        {
            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();
            string ilanstr = "select * from tbilan order by ilanid desc";
            SqlDataAdapter sdilan = new SqlDataAdapter(ilanstr, conn);
            DataTable dtilan = new DataTable();
            sdilan.Fill(dtilan);

            dgilan.DataSource = dtilan;
            conn.Close();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection conn= new SqlConnection(baglantistr);
            conn.Open();
            string katstr = "select * from tbkategori";
            SqlDataAdapter sdkat=new SqlDataAdapter(katstr,conn);
            DataTable dtkat = new DataTable();
            sdkat.Fill(dtkat);

            cmbkat.ValueMember = "katid";
            cmbkat.DisplayMember = "katad";
            cmbkat.DataSource = dtkat;


            //şimdi il tablosu yükleniyor
            string ilstr = "select * from tbil";
            SqlDataAdapter sdil=new SqlDataAdapter(ilstr,conn);
            DataTable dtil=new DataTable();
            sdil.Fill(dtil);

            cmil.ValueMember = "ilno";
            cmil.DisplayMember = "ilad";
            cmil.DataSource = dtil;


            //ilce yükleniyor.
            string ilcestr = "select * from tbilce";
            SqlDataAdapter sdilce=new SqlDataAdapter(ilcestr,conn);
            DataTable dtilce=new DataTable();
            sdilce.Fill(dtilce);
            cmbilce.ValueMember = "ilceno";
            cmbilce.DisplayMember = "ilcead";
            cmbilce.DataSource = dtilce;

            tazele();


        }

        private void cmil_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ilce yükleniyor.
            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();

            string ilcestr = "select * from tbilce where ilid="+cmil.SelectedValue;
            SqlDataAdapter sdilce = new SqlDataAdapter(ilcestr, conn);
            DataTable dtilce = new DataTable();
            sdilce.Fill(dtilce);
            cmbilce.ValueMember = "ilceno";
            cmbilce.DisplayMember = "ilcead";
            cmbilce.DataSource = dtilce;

            conn.Close();
        }

        private void btnFiltre_Click(object sender, EventArgs e)
        {
            FiltreFrm filtrefrm = new FiltreFrm();
            filtrefrm.Show();
            

        }
    }
}
