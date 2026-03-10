using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AkademikADOApp
{
    public partial class Form1 : Form
    {
        string connString = @"Data Source=LAPTOP-7SOCNODM\ANDHIKA1; Initial Catalog=DBAkademikADO; Integrated Security=True";
        SqlConnection conn;

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ADO.NET Connection Manager";
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn == null) conn = new SqlConnection(connString);

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                    lblStatus.Text = "Status : Database Connected";
                    lblStatus.ForeColor = Color.Green;
                    MessageBox.Show("Koneksi ke database berhasil!");
                }
            }
            catch (Exception ex)
            {
                // Pesan ini akan muncul jika nama server atau DB masih salah
                MessageBox.Show("Koneksi gagal : " + ex.Message);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (conn != null && conn.State != ConnectionState.Closed)
            {
                conn.Close();
                lblStatus.Text = "Status : Database Disconnected";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("Koneksi diputuskan!");
            }
        }
    }
}