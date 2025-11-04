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
    public partial class FiltreFrm : Form
    {
        public FiltreFrm()
        {
            InitializeComponent();
        }
        public string baglantistr = "Server=10.10.88.248;Database=dbsahibinden;User Id=ogrenci;Password=sanane";

        private void FiltreFrm_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();

           
            string katstr = "select * from tbkategori";
            SqlDataAdapter sdkat = new SqlDataAdapter(katstr, conn);
            DataTable dtkat = new DataTable();
            sdkat.Fill(dtkat);
            cmbKategori.ValueMember = "katid";
            cmbKategori.DisplayMember = "katad";
            cmbKategori.DataSource = dtkat;

            
            string ilstr = "select * from tbil";
            SqlDataAdapter sdil = new SqlDataAdapter(ilstr, conn);
            DataTable dtil = new DataTable();
            sdil.Fill(dtil);
            cmbİL.ValueMember = "ilno";
            cmbİL.DisplayMember = "ilad";
            cmbİL.DataSource = dtil;


            string ilcestr = "select * from tbilce";
            SqlDataAdapter sdilce = new SqlDataAdapter(ilcestr, conn);
            DataTable dtilce = new DataTable();
            sdilce.Fill(dtilce);
            cmbİlce.ValueMember = "ilceno";
            cmbİlce.DisplayMember = "ilcead";
            cmbİlce.DataSource = dtilce;

            conn.Close();
        }

        private void cmbİL_SelectedIndexChanged(object sender, EventArgs e)
        {
           

            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();

            string ilcestr = "select * from tbilce where ilid = @ilid";
            SqlDataAdapter sdilce = new SqlDataAdapter(ilcestr, conn);
            sdilce.SelectCommand.Parameters.AddWithValue("@ilid", cmbİL.SelectedValue);

            DataTable dtilce = new DataTable();
            sdilce.Fill(dtilce);

            cmbİlce.ValueMember = "ilceno";
            cmbİlce.DisplayMember = "ilcead";
            cmbİlce.DataSource = dtilce;

            conn.Close();
        }
        private void btnListele_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();
            string kodstr = "spilanlisteee";
            SqlCommand cmdListe = new SqlCommand(kodstr,conn);
            cmdListe.CommandType = CommandType.StoredProcedure;
            cmdListe.Connection= conn;
            cmdListe.CommandText = "spilanlisteee";
            cmdListe.Parameters.AddWithValue("@vkatid",cmbKategori.SelectedValue);
            cmdListe.Parameters.AddWithValue("@bastarih",BasTarih.Value);
            cmdListe.Parameters.AddWithValue("@bittarih", SonTarih.Value);
            cmdListe.Parameters.AddWithValue("@ilid",cmbİL.SelectedValue);
            cmdListe.Parameters.AddWithValue("@ilceid",cmbİlce.SelectedValue);


            SqlDataAdapter da = new SqlDataAdapter(cmdListe);
            DataTable dt=new DataTable();
            da.Fill(dt);

            Dgİlan.DataSource= dt;
            conn.Close();
        }
    }
}

