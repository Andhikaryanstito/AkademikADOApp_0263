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

namespace AkademikADOApp
{
    public partial class Form1 : Form
    {
        string connString = @"Data Source=DESKTOP-RAM20FI\APRILIYA; Initial Catalog=DBAkademikADO; Integrated Security=True";
        SqlConnection conn;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(connString);
                conn.Open();
                lblStatus.Text = "Status : Database Connected";
                // --- TAMBAHAN BARU: WARNA HIJAU ---
                lblStatus.ForeColor = Color.Green;
                MessageBox.Show("Koneksi ke database berhasil!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal : " + ex.Message);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
                lblStatus.Text = "Status : Database Disconnected";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("Koneksi diputuskan!");
            }
        }
    }
}