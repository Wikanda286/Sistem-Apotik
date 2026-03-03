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
    public partial class frmJual : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemApotik.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmJual()
        {
            koneksi.Close();
            InitializeComponent();
            idUser();
            getID();
            try
            {
                harga();
            }
            catch (Exception ex)
            {

            }
            kosong();
            kodeOtomatis();
            cmbID.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvTampil.AllowUserToAddRows = false;
        }

        private void kodeOtomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_HJUAL order by NONOTA desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["NONOTA"].ToString();
                int valkode = Convert.ToInt32(kode.Substring(2, 3));
                String kodefix = (valkode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtNota.Text = "NO00" + kodefix;
                    txtNo.Text = "NO00" + kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtNota.Text = "NO0" + kodefix;
                    txtNo.Text = "NO0" + kodefix;
                }
                else if (kodefix.Length == 3)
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

        private void idUser()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_USER",koneksi);
            rs = cmd.ExecuteReader();

            if(rs.HasRows)
            {
                while(rs.Read())
                {
                    cmbUser.Items.Add(rs["IDUSER"]);
                }
            }
            rs.Close();
            cmd.Dispose();
            cmbUser.SelectedIndex = 0;
            koneksi.Close();
        }

        private void kosong()
        {
            txtJumlah.Clear();
            txtHJ.Clear();
            txtHB.Clear();

            txtNota.Enabled = false;
            cmbUser.Enabled = false;
            txtNo.Enabled = false;
            txtHJ.Enabled = false;
            txtHB.Enabled = false;
        }

        private void getID()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_OBAT",koneksi);
            rs = cmd.ExecuteReader() ;
           

            if(rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbID.Items.Add(rs["IDOBAT"].ToString() + " - " + rs["NAMA"].ToString());
                }
            }
            cmbID.SelectedIndex = 0;
            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        private void harga()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from T_OBAT where IDOBAT = '" + cmbID.Text.Substring(0, 5) + "'", koneksi);
            rs = cmd.ExecuteReader() ;
            

            if(rs.HasRows)
            {
                while (rs.Read())
                {
                    txtHJ.Text = string.Format("{0:n0}", double.Parse(rs["HGJUAL"].ToString()));
                    txtHB.Text = string.Format("{0:n0}", double.Parse(rs["HGBELI"].ToString()));
                }  
            }
            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        double hf;
        private void tambah()
        {
            koneksi.Close();
            koneksi.Open();
            cmd = new SqlCommand("select * from T_OBAT where IDOBAT = '" + cmbID.Text.Substring(0,5) + "'",koneksi);
            rs = cmd.ExecuteReader();

            if(rs.HasRows)
            {
               while(rs.Read())
                {
                    int stok = int.Parse(rs["STOK"].ToString());
                    int jumlahBeli = int.Parse(txtJumlah.Text.ToString().Replace(",", ""));
                    if (jumlahBeli > stok)
                    {
                        MessageBox.Show("Jumlah Barang melebihi stok", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        if (txtDiskon.Text == "")
                        {
                            MessageBox.Show("Diskon mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (txtJumlah.Text == "")
                        {
                            MessageBox.Show("Jumlah Barang mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (txtHJ.Text == "")
                        {
                            MessageBox.Show("Silahkan pilih ID Obat terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (txtJumlah.Text == "")
                        {
                            MessageBox.Show("Silahkan pilih ID Obat terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            int row = dgvTampil.Rows.Add();
                            dgvTampil.Rows[row].Cells[0].Value = txtNo.Text;
                            dgvTampil.Rows[row].Cells[1].Value = cmbID.Text.Substring(0, 5);
                            dgvTampil.Rows[row].Cells[4].Value = txtJumlah.Text;
                            dgvTampil.Rows[row].Cells[3].Value = txtHB.Text;
                            dgvTampil.Rows[row].Cells[2].Value = txtHJ.Text;
                            double h;
                            h = double.Parse(txtJumlah.Text) * double.Parse(txtHJ.Text);
                            double diskon = h - double.Parse(txtDiskon.Text);
                            dgvTampil.Rows[row].Cells[5].Value = string.Format("{0:n0}", double.Parse(txtDiskon.Text));
                            dgvTampil.Rows[row].Cells[6].Value = string.Format("{0:n0}", diskon);
                            hf += diskon;
                            txtHarga.Text = string.Format("{0:n0}", double.Parse(hf.ToString()));
                        }
                    }
                }
            }
            koneksi.Close();
        }

        private void simpan()
        {
            /* for (int i = 0; i < dgvTampil.Rows.Count; i++)
             {
                 koneksi.Open();
                 cmd = new SqlCommand("select * from T_OBAT where IDOBAT = '" + dgvTampil.Rows[i].Cells[1].Value + "'",koneksi);
                 rs = cmd.ExecuteReader();
                 rs.Read();

                 int stok = int.Parse(dgvTampil.Rows[i].Cells[4].Value);

                 if (dgvTampil.Rows[i].Cells[4].Value => rs["stok"])
                 {
                     MessageBox.Show("Jumlah Beli melebihi stok !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     dgvTampil.Rows.Remove(dgvTampil.CurrentRow);
                 }
                 else
                 {
                     koneksi.Close();

             }*/
            koneksi.Open();
            SqlTransaction transaksi = koneksi.BeginTransaction();
            try
            {
                cmd = new SqlCommand("insert into T_HJUAL values ('" + txtNota.Text + "','" + cmbUser.Text + "','" + cmbTgl.Value.ToString("yyyy-MM-dd") + "','" + txtHarga.Text.Replace(",", "") + "')", koneksi, transaksi);
                cmd.ExecuteNonQuery();

                for (int i = 0; i < dgvTampil.Rows.Count; i++)
                {
                    cmd = new SqlCommand("insert into T_DJUAL(NONOTA,IDOBAT,HGJUAL,HGBELI,QTY,DISKON) values ('" + dgvTampil.Rows[i].Cells[0].Value + "','" + dgvTampil.Rows[i].Cells[1].Value.ToString() + "','" +
                                        dgvTampil.Rows[i].Cells[2].Value.ToString().Replace(",", "") + "','" + dgvTampil.Rows[i].Cells[3].Value.ToString().Replace(",", "") + "','" + dgvTampil.Rows[i].Cells[4].Value.ToString().Replace(",", "") +
                                        "','" + dgvTampil.Rows[i].Cells[5].Value.ToString().Replace(",", "") + "')", koneksi, transaksi);
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand("update T_OBAT set STOK = STOK - '" + dgvTampil.Rows[i].Cells[4].Value.ToString().Replace(",", "") + "' where IDOBAT = '" + dgvTampil.Rows[i].Cells[1].Value + "'", koneksi, transaksi);
                    cmd.ExecuteNonQuery();
                }
                transaksi.Commit();
                MessageBox.Show("Data berhasil diproses", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                transaksi.Rollback();
                MessageBox.Show(ex.Message);
            }
            hf = 0;
            txtHarga.Clear();
            koneksi.Close();
        }



        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txtDiskon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            
        }

        private void txtJumlah_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            try
            {
                txtJumlah.Text = string.Format("{0:n0}", double.Parse(txtJumlah.Text));
                txtJumlah.SelectionStart = txtJumlah.Text.Length;
            }
            catch (Exception ex)
            {

            }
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

        private void bntKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void cmbID_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            harga();
        }

        private void txtHarga_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvTampil.CurrentCell == null)
            {
                MessageBox.Show("Silahkan isi data terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                double hs = double.Parse(dgvTampil.CurrentRow.Cells[6].Value.ToString());
                hf = double.Parse(txtHarga.Text.ToString().Replace(",", "")) - hs;
                txtHarga.Text = string.Format(hf.ToString());
                dgvTampil.Rows.Remove(dgvTampil.CurrentRow);
            }
        }

        private void frmJual_Load(object sender, EventArgs e)
        {

        }

        private void txtDiskon_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtDiskon.Text = string.Format("{0:n0}", double.Parse(txtDiskon.Text));
                txtDiskon.SelectionStart = txtDiskon.Text.Length;
            }
            catch (Exception ex)
            {

            }
        }
    }
}
