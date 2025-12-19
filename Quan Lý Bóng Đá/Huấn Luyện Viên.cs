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
    public partial class Huấn_Luyện_Viên : Form
    {
        public Huấn_Luyện_Viên()
        {
            InitializeComponent();
        }
        string chuoiketnoi = "SERVER =ADMIN-PC; DATABASE = QuanLyDoiBong; USER ID = sa; pwd = Laptrinh@@123";


        private void btnThem_Click(object sender, EventArgs e)
        {
            string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";
            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                string sql = "INSERT INTO HuanLuyenVien (HoTen, NgaySinh, KinhNghiem, ChucDanh) VALUES (@HoTen, @NgaySinh, @KinhNghiem, @ChucDanh)";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value.Date);
                    cmd.Parameters.AddWithValue("@KinhNghiem", txtKinhNghiem.Text);

                    cmd.Parameters.AddWithValue("@ChucDanh", txtChucDanh.Text);

                    ketnoi.Open();
                    cmd.ExecuteNonQuery();
                    ketnoi.Close();
                }
            }
            LoadData();

        }

        private void Huấn_Luyện_Viên_Load(object sender, EventArgs e)
        {
            LoadData();

        }
        private void LoadData()
        {
            string chuoiketnoi = "SERVER=ADMIN-PC;DATABASE=QuanLyDoiBong;USER ID=sa;PWD=Laptrinh@@123";

            using (SqlConnection ketnoi = new SqlConnection(chuoiketnoi))
            {
                ketnoi.Open();

                // Tải dữ liệu từ bảng CauThu
                string sql = "SELECT HLVID, HoTen FROM HuanLuyenVien";
                using (SqlCommand cmd = new SqlCommand(sql, ketnoi))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    listView1.Items.Clear();

                    while (reader.Read())
                    {
                        ListViewItem liv = new ListViewItem(reader["HoTen"].ToString());
                        liv.SubItems.Add(reader["HLVID"].ToString());
                        //liv.SubItems.Add(reader["columnHeader3"].ToString());
                        //liv.SubItems.Add(((DateTime)reader["columnHeader4"]).ToString("yyyy-MM-dd"));
                        listView1.Items.Add(liv);
                    }
                    reader.Close();
                }
            }
            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                string query = "SELECT HLVID, HoTen FROM HuanLuyenVien";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                //lvHuấnLuyệnViên.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["HLVID"].ToString());
                    item.SubItems.Add(row["HLVID"].ToString());
                   // lvHuấnLuyệnViên.Items.Add(item);
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            this.Close();
            TrangChu chu = new TrangChu();
            chu.Show();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
