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
    public partial class frmObat : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmObat()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkanData();
            kosong();
            nonaktif();
            cmbCari.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJenis.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void tampilkanData()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from T_OBAT",koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNama.Enabled = false;
            cmbJenis.Enabled = false;
            txtHJ.Enabled = false;
            txtHB.Enabled = false;
            txtStok.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnBatal.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void aktif()
        {
            txtNama.Enabled = true;
            cmbJenis.Enabled = true;
            txtHJ.Enabled = true;
            txtHB.Enabled = true;
            txtStok.Enabled = true;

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
            txtHJ.Clear();
            txtHB.Clear();
            txtStok.Clear();
            cmbJenis.SelectedIndex = 0;
            cmbCari.SelectedIndex = 0;
        }

        private void cari()
        {
            String sql;
            if(cmbCari.Text == "Stok")
            {
                sql = "select * from T_OBAT where STOK like '%" + txtCari.Text + "%'"; 
            }
            else if(cmbCari.Text == "Nama Obat")
            {
                sql = "select * from T_OBAT where NAMA like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Jenis")
            {
                sql = "select * from T_OBAT where HGJUAL like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Harga Jual")
            {
                sql = "select * from T_OBAT where HGJUAL like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Harga Beli")
            {
                sql = "select * from T_OBAT where HDBELI like '%" + txtCari.Text + "%'";
            }
            else 
            {
                sql = "select * from T_OBAT where IDOBAT like '%" + txtCari.Text + "%'";
            }

            SqlDataAdapter da = new SqlDataAdapter(sql,koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void ambilData()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtID.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtNama.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            cmbJenis.Text =  dgvTampil.Rows[row].Cells[2].Value.ToString();
            txtHJ.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            txtHB.Text =  dgvTampil.Rows[row].Cells[4].Value.ToString();
            txtStok.Text = dgvTampil.Rows[row].Cells[5].Value.ToString();
        }

        private void kodeOtomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_OBAT order by IDOBAT desc",koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["IDOBAT"].ToString();
                int valkode = Convert.ToInt32(kode.Substring(2,3));
                String kodefix = (valkode + 1).ToString();

                if(kodefix.Length == 1)
                {
                    txtID.Text = "OB00" + kodefix;
                }
                else if(kodefix.Length == 2)
                {
                    txtID.Text = "OB0" + kodefix;
                }
                else if(kodefix.Length == 3)
                {
                    txtID.Text = "OB" + kodefix;
                }
            }
            else
            {
                txtID.Text = "OB001";
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        private void simpan()
        {
            koneksi.Open();
            String hj = txtHJ.Text.Replace(",","");
            String hb = txtHB.Text.Replace(",", "");
            String s = txtStok.Text.Replace(",", "");
            cmd = new SqlCommand("insert into T_OBAT values ('" + txtID.Text +  "','" + txtNama.Text + "','" + cmbJenis.Text + "','" + hj + "','" + hb +
                                 "','" + s + "')",koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil disimpan","Informasi",MessageBoxButtons.OK,MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void ubah()
        {
            koneksi.Open();
            String hj = txtHJ.Text.Replace(",", "");
            String hb = txtHB.Text.Replace(",", "");
            String s = txtStok.Text.Replace(",", "");
            cmd = new SqlCommand("update T_OBAT set NAMA = '" + txtNama.Text +
                                 "', JENIS = '" + cmbJenis.Text + 
                                 "', HGJUAL = '" + hj + 
                                 "', HGBELI = '" + hb +
                                 "', STOK = '" + s + 
                                 "' where IDOBAT = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete T_OBAT where IDOBAT = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtHJ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(char.IsControl(e.KeyChar) && char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtHB_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) && char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtHJ_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtHJ.Text = string.Format("{0:n0}", double.Parse(txtHJ.Text));
                txtHJ.SelectionStart = txtHJ.Text.Length;
            }catch(Exception ex)
            {

            }
        }

        private void txtHB_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtHB.Text = string.Format("{0:n0}", double.Parse(txtHB.Text));
                txtHB.SelectionStart = txtHB.Text.Length;
            }
            catch (Exception ex)
            {

            }
        }

        private void txtStok_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtStok.Text = string.Format("{0:n0}", double.Parse(txtStok.Text));
                txtStok.SelectionStart = txtStok.Text.Length;
            }
            catch (Exception ex)
            {

            }
        }

        private void txtStok_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) && char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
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
            if(txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu","Warning",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }else if(txtNama.Text == "")
            {
                MessageBox.Show("Nama Obat mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtHJ.Text == "")
            {
                MessageBox.Show("Harga Jual mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtHB.Text == "")
            {
                MessageBox.Show("Harga Beli mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if(txtStok.Text == "")
            {
                MessageBox.Show("Stok mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult ask = MessageBox.Show("Yakin data akan disimpan ?","Simpan Data",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
                if(ask == DialogResult.Yes)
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
            ambilData();
            btnSimpan.Enabled = false;
        }

        private void dgvTampil_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                int row = dgvTampil.CurrentCell.RowIndex;
                if (e.ColumnIndex == 3 || e.ColumnIndex == 4 || e.ColumnIndex == 5 && e.RowIndex >= row)
                {
                    if (e.Value != null && double.TryParse(e.Value.ToString(), out double cellValue))
                    {
                        e.Value = cellValue.ToString("N0");
                        e.FormattingApplied = true;
                    }
                }
            }
            catch(Exception ex) 
            {
            
            }
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void frmObat_Load(object sender, EventArgs e)
        {

        }
    }
}
