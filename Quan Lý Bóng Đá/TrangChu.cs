using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NHAN
{
    public partial class TrangChu : Form
    {
        public TrangChu()
        {
            InitializeComponent();
        }








        private void bntcauthu_Click(object sender, EventArgs e)
        {
            Cầu_Thủ cauthu = new Cầu_Thủ();
            cauthu.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ĐỘIBÓNG doibong = new ĐỘIBÓNG(); 
            doibong.Show(); 
            this.Hide();    
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Huấn_Luyện_Viên hvl = new Huấn_Luyện_Viên();    
            hvl.Show();
            this.Hide();
        }

       private void button3_Click(object sender, EventArgs e)
        {
            BẢNG_XẾP_HẠNG bxh = new BẢNG_XẾP_HẠNG();  
            bxh.Show();
            this.Hide();
        }

       

        private void TrangChu_Load(object sender, EventArgs e)
        {
           
                using (SqlConnection conn = new SqlConnection())
                {
                    string query = "SELECT * FROM Players";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    
                    
                }
            }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
       
        }

        private void button5_Click(object sender, EventArgs e)
        {
            {
                // Đặt liên kết muốn mở
                string url = "https://www.24h.com.vn/bong-da-c48.html";

                // Mở liên kết trong trình duyệt mặc định
                System.Diagnostics.Process.Start(url);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();

          
            TrangChu trangChuForm = new TrangChu(); 
            trangChuForm.Show(); 
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }

