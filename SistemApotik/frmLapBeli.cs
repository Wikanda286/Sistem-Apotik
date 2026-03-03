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

namespace SistemApotik
{
    public partial class frmLapBeli : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public static string id;
        public static string noNota;

        public frmLapBeli()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
        }

        private void tampilkandata()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from v_beli", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            noNota = dgvTampil.Rows[row].Cells[0].Value.ToString();
            id = dgvTampil.Rows[row].Cells[1].Value.ToString();
            this.Hide();
            frmLapDetailBeli frm = new frmLapDetailBeli();
            frm.ShowDialog();
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from v_beli where [Tanggal Beli] between '" + cmbTglAwal.Value.ToString("yyyy-MM-dd") + "' and '" +
                                                   cmbTglakhir.Value.ToString("yyyy-MM-dd") + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void btnkeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            cmbTglAwal.Value = DateTime.Now;
            cmbTglakhir.Value = DateTime.Now;
            tampilkandata();
        }

        private void frmLapBeli_Load(object sender, EventArgs e)
        {

        }
    }
}
