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
    public partial class frmUser : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmUser()
        {
            koneksi.Close();
            InitializeComponent();
            kosong();
            nonaktif();
            tampilkanData();
            cmbCari.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAkses.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void tampilkanData()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from T_USER", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNama.Enabled = false;
            txtPassword.Enabled = false;
            cmbAkses.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnBatal.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void aktif()
        {
            txtNama.Enabled = true;
            txtPassword.Enabled = true;
            cmbAkses.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnBatal.Enabled = true;
            btnHapus.Enabled = true;
        }

        private void kosong()
        {
            txtID.Clear();
            txtNama.Clear();
            txtPassword.Clear();
            cmbAkses.SelectedIndex = 0;
            cmbCari.SelectedIndex = 0;
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "AKSES")
            {
                sql = "select * from T_USER where AKSES like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Username")
            {
                sql = "select * from T_USER where PENGGUNA like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Password")
            {
                sql = "select * from T_USER where SANDI like '%" + txtCari.Text + "%'";
            }

            else
            {
                sql = "select * from T_USER where IDUSER like '%" + txtCari.Text + "%'";
            }

            SqlDataAdapter da = new SqlDataAdapter(sql, koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void ambilData()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtID.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtNama.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            txtPassword.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            cmbAkses.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
        }

        private void kodeOtomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_USER order by IDUSER desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["IDUSER"].ToString();
                int valkode = Convert.ToInt32(kode.Substring(2, 3));
                String kodefix = (valkode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtID.Text = "US00" + kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtID.Text = "US0" + kodefix;
                }
                else if (kodefix.Length == 3)
                {
                    txtID.Text = "US" + kodefix;
                }
            }
            else
            {
                txtID.Text = "US001";
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        private void simpan()
        {
            koneksi.Open();
            cmd = new SqlCommand("insert into T_USER values ('" + txtID.Text + "','" + txtNama.Text + "','" + txtPassword.Text + "','" + cmbAkses.Text + "')", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update T_USER set PENGGUNA = '" + txtNama.Text +
                                 "', SANDI = '" + txtPassword.Text +
                                 "', AKSES = '" + cmbAkses.Text +
                                 "' where IDUSER = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete T_USER where IDUSER = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            aktif();
            kodeOtomatis();
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtNama.Text == "")
            {
                MessageBox.Show("Username mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtPassword.Text == "")
            {
                MessageBox.Show("Password mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult ask = MessageBox.Show("Yakin data akan disimpan ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (ask == DialogResult.Yes)
                {
                    simpan();
                    kosong();
                    nonaktif();
                }
                tampilkanData();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            DialogResult ask = MessageBox.Show("Yakin data akan diubah ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (ask == DialogResult.Yes)
            {
                ubah();
                kosong();
                nonaktif();
            }
            tampilkanData();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            DialogResult ask = MessageBox.Show("Yakin data akan dihapus ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (ask == DialogResult.Yes)
            {
                hapus();
                kosong();
                nonaktif();
            }
            tampilkanData();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkanData();
        }

        private void bntKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            aktif();
            ambilData();
            btnSimpan.Enabled = false;
        }
    }
}
