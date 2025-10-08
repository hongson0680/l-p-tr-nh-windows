using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2380601916_LeHongSon_TH3_bai3
{
    public partial class ThemSinhVien : Form
    {

        public SinhVien SinhVienMoi { get; private set; }

        public ThemSinhVien()
        {
            InitializeComponent();
        }

        private void ThemSinhVien_Load(object sender, EventArgs e)
        {

        }

        private void lblMSSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vui lòng nhập Mã số sinh viên");

        }

        private void lblTenSinhVien_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vui lòng nhập Tên sinh viên");

        }

        private void lblKhoa_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vui lòng chọn Khoa");

        }

        private void lblDTB_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Điểm trung bình từ 0 đến 10");

        }

        private void txtMSSV_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtMSSV.Text, "^[0-9]*$"))
            {
                MessageBox.Show("MSSV chỉ được nhập số!");
                txtMSSV.Text = "";
            }
        }

        private void txtTenSinhVien_TextChanged(object sender, EventArgs e)
        {
            string ten = txtTenSinhVien.Text;

            if (string.IsNullOrWhiteSpace(ten))
            {
                
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(ten, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                MessageBox.Show("Tên sinh viên không được chứa số hoặc ký tự đặc biệt!");
                txtTenSinhVien.Text = "";
            }
        }

        private void cbbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đã chọn khoa: " + cbbKhoa.SelectedItem.ToString());

        }

        private void txtDTB_TextChanged(object sender, EventArgs e)
        {
            string input = txtDTB.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                return; 
            }

            double dtb;
            if (!double.TryParse(input, out dtb))
            {
                MessageBox.Show("Điểm trung bình phải là số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDTB.Text = "";
                return;
            }

            if (dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm trung bình chỉ được nhập trong khoảng 0 - 10!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDTB.Text = "";
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            string ten = txtTenSinhVien.Text.Trim();
            string khoa = cbbKhoa.SelectedItem != null ? cbbKhoa.SelectedItem.ToString() : "";
            string dtbText = txtDTB.Text.Trim();

            if (string.IsNullOrWhiteSpace(mssv) ||
                string.IsNullOrWhiteSpace(ten) ||
                string.IsNullOrWhiteSpace(khoa) ||
                string.IsNullOrWhiteSpace(dtbText))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!double.TryParse(dtbText, out double dtb) || dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm trung bình phải từ 0 đến 10!");
                return;
            }

            SinhVienMoi = new SinhVien
            {
                MSSV = mssv,
                Ten = ten,
                Khoa = khoa,
                DTB = dtb
            };

            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void cbbKhoa_Validating(object sender, CancelEventArgs e)
        {
            if (!cbbKhoa.Items.Contains(cbbKhoa.Text))
            {
                MessageBox.Show("Ngành/khoa không hợp lệ! Vui lòng chọn trong danh sách có sẵn.");
                cbbKhoa.Text = ""; 
                e.Cancel = true;   
            }
        }
    }
}
