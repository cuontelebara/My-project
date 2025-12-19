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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NHAN
{
    public partial class ĐỘIBÓNG : Form
    {
        private string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";

        public ĐỘIBÓNG()

        {
            InitializeComponent();
        }

        private void ĐỘIBÓNG_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadHuanLuyenVien();

        }
        private void LoadHuanLuyenVien()
        {
            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                string query = "SELECT HLVID, HoTen FROM HuanLuyenVien";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);
                combohlv.DisplayMember = "HoTen";
                combohlv.ValueMember = "HLVID";
                combohlv.DataSource = dt;
            }
        }
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                string query = "SELECT DoiBongID, TenDoi FROM DoiBong";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);
                listView.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["DoiBongID"].ToString());
                    item.SubItems.Add(row["TenDoi"].ToString());
                    listView.Items.Add(item);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                conn.Open();
                string query = "INSERT INTO [QuanLyDoiBong].[dbo].[DoiBong] (TenDoi, HLVID) VALUES (@TenDoi, @HLVID)";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@TenDoi", txtTenDoi.Text);
                    command.Parameters.AddWithValue("@HLVID", combohlv.SelectedValue);
                    command.ExecuteNonQuery();
                }
            }
            LoadData(); // Tải lại dữ liệu sau khi thêm
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                if (listView.SelectedItems.Count == 0) return;

                string doiBongID = listView.SelectedItems[0].SubItems[0].Text;

                using (SqlConnection conn = new SqlConnection(chuoiketnoi))
                {
                    conn.Open();
                    string query = "DELETE FROM [QuanLyDoiBong].[dbo].[DoiBong] WHERE DoiBongID = @DoiBongID";
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@DoiBongID", doiBongID);
                        command.ExecuteNonQuery();
                    }
                }
                LoadData(); 

            }

        
            }

        private void bntsua_Click(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count == 0) return;

            string doiBongID = listView.SelectedItems[0].SubItems[0].Text;

            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                conn.Open();
                string query = "UPDATE [QuanLyDoiBong].[dbo].[DoiBong] SET TenDoi = @TenDoi, HLVID = @HLVID WHERE DoiBongID = @DoiBongID";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@TenDoi", txtTenDoi.Text);
                    command.Parameters.AddWithValue("@HLVID", combohlv.SelectedValue);
                    command.Parameters.AddWithValue("@DoiBongID", doiBongID);
                    command.ExecuteNonQuery();
                }
            }
            LoadData(); 
        }

        private void listView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count == 0) return;

            ListViewItem item = listView.SelectedItems[0];
            txtTenDoi.Text = item.SubItems[1].Text;
            combohlv.SelectedValue = item.SubItems[2].Text; 
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            TrangChu chu = new TrangChu();  
            chu.Show();
        }
    }

        
        
    }

