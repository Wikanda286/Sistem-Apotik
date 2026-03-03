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
    public partial class frmSupplier : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmSupplier()
        {
            koneksi.Close();
            InitializeComponent();
            kosong();
            nonaktif();
            tampilkanData();
        }

        private void tampilkanData()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from T_SUPPLIER", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNama.Enabled = false;
            txtAlamat.Enabled = false;
            txtNo.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            btnBatal.Enabled = false;
        }

        private void aktif()
        {
            txtNama.Enabled = true;
            txtAlamat.Enabled = true;
            txtNo.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
            btnBatal.Enabled = true;
        }

        private void kosong()
        {
            txtID.Clear();
            txtNama.Clear();
            txtAlamat.Clear();
            txtNo.Clear();
            cmbCari.SelectedIndex = 0;
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID Supplier")
            {
                sql = "select * from T_SUPPLIER where IDSUP like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nama Supplier")
            {
                sql = "select * from T_SUPPLIER where NAMA like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Alamat")
            {
                sql = "select * from T_SUPPLIER where ALAMAT like '%" + txtCari.Text + "%'";
            }

            else
            {
                sql = "select * from T_SUPPLIER where NOTELP like '%" + txtCari.Text + "%'";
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
            txtAlamat.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            txtNo.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
        }

        private void kodeOtomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_SUPPLIER order by IDSUP desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["IDSUP"].ToString();
                int valkode = Convert.ToInt32(kode.Substring(2, 3));
                String kodefix = (valkode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtID.Text = "SP00" + kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtID.Text = "SP0" + kodefix;
                }
                else if (kodefix.Length == 3)
                {
                    txtID.Text = "SP" + kodefix;
                }
            }
            else
            {
                txtID.Text = "SP001";
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        private void simpan()
        {
            koneksi.Open();
            cmd = new SqlCommand("insert into T_SUPPLIER values ('" + txtID.Text + "','" + txtNama.Text + "','" + txtAlamat.Text + "','" + txtNo.Text + "')", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update T_SUPPLIER set NAMA = '" + txtNama.Text +
                                 "', ALAMAT = '" + txtAlamat.Text +
                                 "', NOTELP = '" + txtNo.Text +
                                 "' where IDSUP = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete T_SUPPLIER where IDSUP = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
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
                MessageBox.Show("Nama Supplier mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtAlamat.Text == "")
            {
                MessageBox.Show("Alamat mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtNo.Text == "")
            {
                MessageBox.Show("No Telepon mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            aktif();
            tampilkanData();
            btnSimpan.Enabled = false;
        }
    }
}
