using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cấu_trúc_If_else
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnxeploai_Click(object sender, EventArgs e)
        {
         
            // Kiểm tra có nhập dữ liệu chưa
            if (string.IsNullOrWhiteSpace(txtdiem.Text))
            {
                MessageBox.Show("Vui lòng nhập điểm trung bình!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtdiem.Focus();
                return;
            }

            double diem;

            // Kiểm tra dữ liệu có phải là số không
            bool isNumber = double.TryParse(txtdiem.Text, out diem);
            if (!isNumber)
            {
                MessageBox.Show("Vui lòng nhập giá trị là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtdiem.Focus();
                return;
            }

            // Kiểm tra điểm hợp lệ (0–10)
            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải nằm trong khoảng từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtdiem.Focus();
                return;
            }

            // Xếp loại
            string xepLoai;
            if (diem >= 8.0)
                xepLoai = "Giỏi";
            else if (diem >= 6.5)
                xepLoai = "Khá";
            else if (diem >= 5.0)
                xepLoai = "Trung bình";
            else
                xepLoai = "Yếu";

            lblketqua.Text = "Xếp loại: " + xepLoai;
        }

        private void lblketqua_Click(object sender, EventArgs e)
        {

        }
    }
}
