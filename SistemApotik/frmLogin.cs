using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemApotik
{
    public partial class frmLogin : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public static String Akses;
        public static String ID;

        public frmLogin()
        {
            koneksi.Close();
            InitializeComponent();
            kosong();
        }

        private void kosong()
        {
            txtNama.Clear();
            txtSandi.Clear();
        }

        /*private void cekNama()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_USER where PENGGUNA = '" + txtNama.Text + "'", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                MessageBox.Show("Username sudah digunakan, silahkan pakai username lain","Warning",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                kosong();
                txtNama.Focus();
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }*/

        private void masuk()
        {
            koneksi.Open();
            if (txtNama.Text == "" || txtSandi.Text == "")
            {
                MessageBox.Show("Username dan Sandi mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtNama.Focus();
            }
            else
            {
                SqlDataAdapter DA = new SqlDataAdapter("select * from t_user where PENGGUNA = '" + txtNama.Text + "' and SANDI = '" + txtSandi.Text + "'", koneksi);
                DataTable DT = new DataTable();
                DA.Fill(DT);

                if (DT.Rows.Count > 0)
                {
                    frmMenu frm = new frmMenu();
                    frm.ShowDialog();
                    this.Hide();
                    koneksi.Close();
                }
                else
                {
                    MessageBox.Show("Kombinasi Username dan Sandi tidak tepat, silahkan coba lagi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    kosong();
                    txtNama.Focus();
                }
            }
            koneksi.Close();
        }

        private void getAkses()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_USER where PENGGUNA = '" + txtNama.Text + "' and SANDI = '" + txtSandi.Text + "'",koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                Akses = rs["AKSES"].ToString();
                ID = rs["IDUSER"].ToString();
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        private void btnMasuk_Click(object sender, EventArgs e)
        {
            //cekNama();
            getAkses();
            masuk();    
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            kosong();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtNama_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = (e.KeyChar == (char)Keys.Space);
        }
    }
}
