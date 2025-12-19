using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NHAN
{
    public partial class BẢN_XẾP_HẠNG : Form
    {
        private string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";

        public BẢN_XẾP_HẠNG()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                ketnoi.Open();
                string sql = "SELECT * FROM BangXepHang";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    listView1.Items.Clear();

                    while (reader.Read())
                    {
                        ListViewItem liv = new ListViewItem(reader["ID"].ToString());
                        liv.SubItems.Add(reader["DoiBongID"].ToString());
                        liv.SubItems.Add(reader["SoTranDa"].ToString());
                        liv.SubItems.Add(reader["SoTranThang"].ToString());
                        liv.SubItems.Add(reader["SoTranHoa"].ToString());
                        liv.SubItems.Add(reader["SoTranThua"].ToString());
                        liv.SubItems.Add(reader["SoBanThang"].ToString());
                        liv.SubItems.Add(reader["SoBanThua"].ToString());
                        liv.SubItems.Add(reader["Diem"].ToString());
                        listView1.Items.Add(liv);
                    }
                    reader.Close();
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                ketnoi.Open();
                string sql = "INSERT INTO BangXepHang (DoiBongID, SoTranDa, SoTranThang, SoTranHoa, SoTranThua, SoBanThang, SoBanThua, Diem) VALUES (@DoiBongID, @SoTranDa, @SoTranThang, @SoTranHoa, @SoTranThua, @SoBanThang, @SoBanThua, @Diem)";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    cmd.Parameters.AddWithValue("@DoiBongID", txtDoiBongID.Text);
                    cmd.Parameters.AddWithValue("@SoTranDa", txtSoTranDa.Text);
                    cmd.Parameters.AddWithValue("@SoTranThang", txtSoTranThang.Text);
                    cmd.Parameters.AddWithValue("@SoTranHoa", txtSoTranHoa.Text);
                    cmd.Parameters.AddWithValue("@SoTranThua", txtSoTranThua.Text);
                    cmd.Parameters.AddWithValue("@SoBanThang", txtSoBanThang.Text);
                    cmd.Parameters.AddWithValue("@SoBanThua", txtSoBanThua.Text);
                    cmd.Parameters.AddWithValue("@Diem", txtDiem.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                ketnoi.Open();
                string sql = "UPDATE BangXepHang SET DoiBongID = @DoiBongID, SoTranDa = @SoTranDa, SoTranThang = @SoTranThang, SoTranHoa = @SoTranHoa, SoTranThua = @SoTranThua, SoBanThang = @SoBanThang, SoBanThua = @SoBanThua, Diem = @Diem WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    cmd.Parameters.AddWithValue("@ID", listView1.SelectedItems[0].Text);
                    cmd.Parameters.AddWithValue("@DoiBongID", txtDoiBongID.Text);
                    cmd.Parameters.AddWithValue("@SoTranDa", txtSoTranDa.Text);
                    cmd.Parameters.AddWithValue("@SoTranThang", txtSoTranThang.Text);
                    cmd.Parameters.AddWithValue("@SoTranHoa", txtSoTranHoa.Text);
                    cmd.Parameters.AddWithValue("@SoTranThua", txtSoTranThua.Text);
                    cmd.Parameters.AddWithValue("@SoBanThang", txtSoBanThang.Text);
                    cmd.Parameters.AddWithValue("@SoBanThua", txtSoBanThua.Text);
                    cmd.Parameters.AddWithValue("@Diem", txtDiem.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                ketnoi.Open();
                string sql = "DELETE FROM BangXepHang WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    cmd.Parameters.AddWithValue("@ID", listView1.SelectedItems[0].Text);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem liv = listView1.SelectedItems[0];
            txtDoiBongID.Text = liv.SubItems[1].Text;
            txtSoTranDa.Text = liv.SubItems[2].Text;
            txtSoTranThang.Text = liv.SubItems[3].Text;
            txtSoTranHoa.Text = liv.SubItems[4].Text;
            txtSoTranThua.Text = liv.SubItems[5].Text;
            txtSoBanThang.Text = liv.SubItems[6].Text;
            txtSoBanThua.Text = liv.SubItems[7].Text;
            txtDiem.Text = liv.SubItems[8].Text;
        }
    }
}
    }
}
