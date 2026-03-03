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
    public partial class frmLapDetailJual : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmLapDetailJual()
        {
            InitializeComponent();
            ambilDataDetail();
            ambilDataHead();
        }

        private void ambilDataDetail()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from T_DJUAL where NONOTA = '" + frmLapJual.noNota + "'" ,koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampilDetail.DataSource = ds.Tables[0];
        }

        private void ambilDataHead()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from V_JUAL where [No Nota] = '" + frmLapJual.noNota + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampilHead.DataSource = ds.Tables[0];
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            this.Dispose();
            frmLapJual frm = new frmLapJual();
            frm.ShowDialog();
        }
    }
}
