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
using System.Xml.Linq;

namespace NHAN
{
    public partial class Cầu_Thủ : Form
    {
        public Cầu_Thủ()
        {
            InitializeComponent();
        }
        SqlConnection ketnoi = null;
        string chuoiketnoi = "SERVER =ADMIN-PC; DATABASE = QuanLyDoiBong; USER ID = sa; pwd = Laptrinh@@123";
        private void LoadData()
        {
            string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";

            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                ketnoi.Open();

                // Tải dữ liệu từ bảng CauThu
                string sql = "SELECT HoTen, ViTri, DoiTuyen, NgaySinh FROM CauThu";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    listView1.Items.Clear();

                    while (reader.Read())
                    {
                        ListViewItem liv = new ListViewItem(reader["HoTen"].ToString());
                        liv.SubItems.Add(reader["ViTri"].ToString());
                        liv.SubItems.Add(reader["DoiTuyen"].ToString());
                        liv.SubItems.Add(((DateTime)reader["NgaySinh"]).ToString("yyyy-MM-dd"));
                        listView1.Items.Add(liv);
                    }
                    reader.Close();
                }
            }
        }
       

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            string selectedName = listView1.SelectedItems[0].SubItems[0].Text;

            string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";
            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                string sql = "UPDATE CauThu SET HoTen = @HoTen, ViTri = @ViTri, NgaySinh = @NgaySinh, DoiTuyen = @DoiTuyen WHERE HoTen = @OldName";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    cmd.Parameters.AddWithValue("@HoTen", txtName.Text);
                    cmd.Parameters.AddWithValue("@ViTri", cmbvitri.Text);
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpngaysinh.Value.Date);
                    cmd.Parameters.AddWithValue("@DoiTuyen", txtTeam.Text);
                    cmd.Parameters.AddWithValue("@OldName", selectedName);

                    ketnoi.Open();
                    cmd.ExecuteNonQuery();
                    ketnoi.Close();
                }
            }
            LoadData(); // Tải lại dữ liệu sau khi sửa
        }

        private void Cầu_Thủ_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          
                string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";
                using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
                {
                    string sql = "INSERT INTO CauThu (HoTen, ViTri, NgaySinh, DoiTuyen) VALUES (@HoTen, @ViTri, @NgaySinh, @DoiTuyen)";
                    using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@HoTen", txtName.Text);
                        cmd.Parameters.AddWithValue("@ViTri", cmbvitri.Text);
                        cmd.Parameters.AddWithValue("@NgaySinh", dtpngaysinh.Value.Date);
                        cmd.Parameters.AddWithValue("@DoiTuyen", txtTeam.Text);

                        ketnoi.Open();
                        cmd.ExecuteNonQuery();
                        ketnoi.Close();
                    }
                }
                LoadData(); // Tải lại dữ liệu sau khi thêm
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
           //Application.Exit();
            this.Close();

            TrangChu trangChuForm = new TrangChu(); 
            trangChuForm.Show();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem liv = listView1.SelectedItems[0];
            txtName.Text = liv.SubItems[0].Text;
            cmbvitri.Text = liv.SubItems[1].Text;
            txtTeam.Text = liv.SubItems[2].Text;
            // Hiển thị ngày sinh dưới dạng ngày tháng năm
            dtpngaysinh.Value = DateTime.Parse(liv.SubItems[3].Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";
            SqlConnection ketnoi = new SqlConnection(chuoiketnoi);

            if (ketnoi.State == ConnectionState.Closed)
                ketnoi.Open();

            SqlCommand cm = new SqlCommand();
            cm.CommandType = CommandType.Text;
            cm.CommandText = "SELECT * FROM CauThu";
            cm.Connection = ketnoi;

            SqlDataReader reader = cm.ExecuteReader();
            listView1.Items.Clear();

            while (reader.Read())
            {
                ListViewItem liv = new ListViewItem(reader["HoTen"].ToString());
                liv.SubItems.Add(reader["ViTri"].ToString());
                liv.SubItems.Add(reader["DoiTuyen"].ToString());
                // Đọc ngày sinh dưới dạng DateTime
                liv.SubItems.Add(((DateTime)reader["NgaySinh"]).ToString("yyyy-MM-dd"));
                listView1.Items.Add(liv);
            }

            reader.Close();
            ketnoi.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                if (listView1.SelectedItems.Count == 0) return;

                string selectedName = listView1.SelectedItems[0].SubItems[0].Text;

                string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";
                using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
                {
                    string sql = "DELETE FROM CauThu WHERE HoTen = @HoTen";
                    using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@HoTen", selectedName);

                        ketnoi.Open();
                        cmd.ExecuteNonQuery();
                        ketnoi.Close();
                    }
                }
                LoadData(); // Tải lại dữ liệu sau khi xóa
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
            TrangChu chu = new TrangChu();
            chu.Show();
        }
    }
}
