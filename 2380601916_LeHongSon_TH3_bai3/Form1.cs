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
    public partial class Form1 : Form
    {
        

        public Form1()
        {
            InitializeComponent();
        }

        private void MENUTHEMMOI_Click(object sender, EventArgs e)
        {
            ThemSinhVien f = new ThemSinhVien();

            if (f.ShowDialog() == DialogResult.OK)
            {
                SinhVien sv = f.SinhVienMoi;
                if (sv != null)
                {
                    int stt = dgvSinhVien.Rows.Cast<DataGridViewRow>()
                                              .Count(r => !r.IsNewRow) + 1;

                    dgvSinhVien.Rows.Add(stt, sv.MSSV, sv.Ten, sv.Khoa, sv.DTB);
                }
            }
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TimKiemSinhVien_Click(object sender, EventArgs e)
        {
            string searchText = TimKiemSinhVien.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.IsNewRow) continue; 

                string tenSV = row.Cells["Ten"].Value?.ToString().ToLower() ?? "";

                row.Visible = tenSV.Contains(searchText);
            }
        }

        private void TimKiemSinhVien_Enter(object sender, EventArgs e)
        {
            string searchText = TimKiemSinhVien.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.IsNewRow) continue; 

                string tenSV = row.Cells["Ten"].Value?.ToString().ToLower() ?? "";

                row.Visible = tenSV.Contains(searchText);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TimKiemSinhVien.KeyDown += TimKiemSinhVien_KeyDown;

        }

        private void TimKiemSinhVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string searchText = TimKiemSinhVien.Text.Trim().ToLower();

                foreach (DataGridViewRow row in dgvSinhVien.Rows)
                {
                    if (row.IsNewRow) continue;

                    string tenSV = row.Cells["Ten"].Value?.ToString().ToLower() ?? "";

                    row.Visible = tenSV.Contains(searchText);
                }

                e.SuppressKeyPress = true; 
            }
        }
    }
}
