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
    public partial class frmBeli : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmBeli()
        {
            koneksi.Close();
            InitializeComponent();
            idObat();
            idUser();
            try
            {
                harga();
            }catch(Exception ex)
            {

            }
            kosong();
            kodeOtomatis();
            cmbID.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvTampil.AllowUserToAddRows = false;
        }

        private void kosong()
        {
            txtJumlah.Clear();
            txtHJ.Clear();
            txtHB.Clear();

            txtNota.Enabled = false;
            txtNo.Enabled = false;
            txtHJ.Enabled = false;
            txtHB.Enabled = false;
        }

        private void kodeOtomatis()
        {
            koneksi.Close();
            koneksi.Open();
            cmd = new SqlCommand("select * from T_HBELI order by NONOTA desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["NONOTA"].ToString();
                int valkode = int.Parse(kode.Substring(2, 3));
                String kodefix = (valkode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtNota.Text = "NO00" + kodefix;
                    txtNo.Text = "NO00" + kodefix;
                }
                else if (kodefix.Length == 1)
                {
                    txtNota.Text = "NO0" + kodefix;
                    txtNo.Text = "NO0" + kodefix;
                }
                if (kodefix.Length == 3)
                {
                    txtNota.Text = "NO" + kodefix;
                    txtNo.Text = "NO" + kodefix;
                }
            }
            else
            {
                txtNota.Text = "NO001";
                txtNo.Text = "NO001";
            }
            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }
        private void idObat()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_OBAT ",koneksi);
            rs = cmd.ExecuteReader();
            

            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbID.Items.Add(rs["IDOBAT"].ToString() + " - " + rs["NAMA"].ToString());
                }  
            }

            rs.Close();
            cmd.Dispose();
            cmbID.SelectedIndex = 0;
            koneksi.Close();
        }

        private void harga()
        {
            koneksi.Close();
            koneksi.Open();
            cmd = new SqlCommand("select * from T_OBAT where IDOBAT = '" + cmbID.Text.Substring(0,5) + "'",koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                txtHJ.Text = string.Format("{0:n0}", double.Parse(rs["HGJUAL"].ToString()));
                txtHB.Text = string.Format("{0:n0}", double.Parse(rs["HGBELI"].ToString()));
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
            koneksi.Close();
        }

        double hf;
        private void tambah()
        {
            int row = dgvTampil.Rows.Add();
            dgvTampil.Rows[row].Cells[0].Value = txtNo.Text;
            dgvTampil.Rows[row].Cells[1].Value = cmbID.Text.Substring(0,5);
            dgvTampil.Rows[row].Cells[4].Value = txtJumlah.Text;
            dgvTampil.Rows[row].Cells[3].Value = txtHB.Text;
            dgvTampil.Rows[row].Cells[2].Value = txtHJ.Text;

            double h;
            h = double.Parse(txtJumlah.Text) * double.Parse(txtHB.Text);
            dgvTampil.Rows[row].Cells[5].Value = string.Format("{0:n0}", h);
            hf += h;
            txtHarga.Text = string.Format("{0:n0}",double.Parse(hf.ToString()));
        }

        private void idUser()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_USER", koneksi);
            rs = cmd.ExecuteReader();

            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbUser.Items.Add(rs["IDUSER"]);
                }
            }
            rs.Close();
            cmd.Dispose();
            cmbUser.SelectedIndex = 0;
            koneksi.Close();
        }

        private void simpan()
        {
            koneksi.Open();
            SqlTransaction transaksi = koneksi.BeginTransaction();
            try
            {
                cmd = new SqlCommand("insert into T_HBELI values ('" + txtNota.Text + "','" + cmbUser.Text +  "','" + cmbTgl.Value.ToString("yyyy-MM-dd") + "','" + txtHarga.Text.Replace(",","") + "')",koneksi,transaksi);
                cmd.ExecuteNonQuery();

                for (int i = 0; i < dgvTampil.Rows.Count; i++)
                {
                    cmd = new SqlCommand("insert into T_DBELI(NONOTA,IDOBAT,HGJUAL,HGBELI,QTY) values ('" + dgvTampil.Rows[i].Cells[0].Value + "','" + dgvTampil.Rows[i].Cells[1].Value.ToString() + "','" +
                                        dgvTampil.Rows[i].Cells[2].Value.ToString().Replace(",", "") + "','" + dgvTampil.Rows[i].Cells[3].Value.ToString().Replace(",", "") + "','" + dgvTampil.Rows[i].Cells[4].Value.ToString().Replace(",", "") + "')", koneksi, transaksi);
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand("update T_OBAT set STOK = STOK + '" + dgvTampil.Rows[i].Cells[4].Value.ToString().Replace(",","") + "' where IDOBAT = '" + dgvTampil.Rows[i].Cells[1].Value + "'",koneksi,transaksi);
                    cmd.ExecuteNonQuery();
                }
                transaksi.Commit();
                MessageBox.Show("Data berhasil diproses","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                transaksi.Rollback();
                MessageBox.Show(ex.Message);
            }
            hf = 0;
            txtHarga.Clear();
            koneksi.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            tambah();
            kosong();
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            simpan();
            kosong();
            kodeOtomatis();
            dgvTampil.Rows.Clear();
            dgvTampil.DataSource = null;

        }

        private void cmbID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            harga();
        }

        private void txtJumlah_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        double h;
        private void btnHapus_Click(object sender, EventArgs e)
        {
            double hs = double.Parse(dgvTampil.CurrentRow.Cells[5].Value.ToString());
            hf = double.Parse(txtHarga.Text.ToString().Replace(",","")) - hs;
            txtHarga.Text = string.Format(hf.ToString());
            dgvTampil.Rows.Remove(dgvTampil.CurrentRow);
            
        }

        private void frmBeli_Load(object sender, EventArgs e)
        {

        }
    }    
}
