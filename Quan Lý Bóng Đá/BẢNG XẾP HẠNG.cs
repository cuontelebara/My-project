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
    public partial class BẢNG_XẾP_HẠNG : Form
    {
        string chuoiketnoi = "Server=ADMIN-PC;Database=QuanLyDoiBong;User Id=sa;Password=Laptrinh@@123;";
        public BẢNG_XẾP_HẠNG()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            string chuoiketnoi = "Server=ADMIN-PC;Database=QuanLyDoiBong;User Id=sa;Password=Laptrinh@@123;";

            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                // Tạo SqlDataAdapter với câu lệnh SELECT để lấy tất cả dữ liệu từ bảng BangXepHang
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM BangXepHang", conn);

                // Tạo DataTable để chứa dữ liệu
                DataTable dataTable = new DataTable();

                // Điền dữ liệu vào DataTable
                adapter.Fill(dataTable);

                //sqlco.DataSource = dataTable;
            }
        }

        private void BẢNG_XẾP_HẠNG_Load(object sender, EventArgs e)
        {
           // LoadData();
        }
        private void load ()
        {
            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                string query = "SELECT TOP (1000) [ID], [DoiBongID], [SoTranDa], [SoTranThang], [SoTranHoa], [SoTranThua], [SoBanThang], [SoBanThua], [Diem] FROM [QuanLyDoiBong].[dbo].[BangXepHang]";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);
                list1.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["ID"].ToString());
                    item.SubItems.Add(row["DoiBongID"].ToString());
                    item.SubItems.Add(row["SoTranDa"].ToString());
                    item.SubItems.Add(row["SoTranThang"].ToString());
                    item.SubItems.Add(row["SoTranHoa"].ToString());
                    item.SubItems.Add(row["SoTranThua"].ToString());
                    item.SubItems.Add(row["SoBanThang"].ToString());
                    item.SubItems.Add(row["SoBanThua"].ToString());
                    item.SubItems.Add(row["Diem"].ToString());
                    list1.Items.Add(item);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void list1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (list1.SelectedItems.Count == 0) return;

            ListViewItem item = list1.SelectedItems[0];
            txtDoiBongID.Text = item.SubItems[1].Text;
            txtSoTranDa.Text = item.SubItems[2].Text;
            txtSoTranThang.Text = item.SubItems[3].Text;
            txtSoTranHoa.Text = item.SubItems[4].Text;
            txtSoTranThua.Text = item.SubItems[5].Text;
            txtSoBanThang.Text = item.SubItems[6].Text;
            txtSoBanThua.Text = item.SubItems[7].Text;
            txtDiem.Text = item.SubItems[8].Text;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (list1.SelectedItems.Count == 0) return;

            ListViewItem item = list1.SelectedItems[0];
            int id = int.Parse(item.SubItems[0].Text);

            using (SqlConnection conn = new SqlConnection(chuoiketnoi))
            {
                conn.Open();
                string query = "UPDATE [QuanLyDoiBong].[dbo].[BangXepHang] SET [DoiBongID] = @DoiBongID, [SoTranDa] = @SoTranDa, [SoTranThang] = @SoTranThang, [SoTranHoa] = @SoTranHoa, [SoTranThua] = @SoTranThua, [SoBanThang] = @SoBanThang, [SoBanThua] = @SoBanThua, [Diem] = @Diem WHERE [ID] = @ID";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@DoiBongID", txtDoiBongID.Text);
                    command.Parameters.AddWithValue("@SoTranDa", txtSoTranDa.Text);
                    command.Parameters.AddWithValue("@SoTranThang", txtSoTranThang.Text);
                    command.Parameters.AddWithValue("@SoTranHoa", txtSoTranHoa.Text);
                    command.Parameters.AddWithValue("@SoTranThua", txtSoTranThua.Text);
                    command.Parameters.AddWithValue("@SoBanThang", txtSoBanThang.Text);
                    command.Parameters.AddWithValue("@SoBanThua", txtSoBanThua.Text);
                    command.Parameters.AddWithValue("@Diem", txtDiem.Text);
                    command.Parameters.AddWithValue("@ID", id);

                    command.ExecuteNonQuery();
                }
            }
            LoadData(); // Reload data after update
        }

        private void button6_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Đánh giá hoàn tất!");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            TrangChu chu = new TrangChu();  
            chu.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
