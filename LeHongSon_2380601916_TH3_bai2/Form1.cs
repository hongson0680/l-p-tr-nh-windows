using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LeHongSon_2380601916_TH3_bai2
{
    public partial class Form1 : Form
    {
        public string MSSV { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }

        public Form1()
        {
            InitializeComponent();
        }

        private void Themmoibtn_Click(object sender, EventArgs e)
        {
            OpenNhapSinhVienForm();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void toolStrip1_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            
        }
        private void OpenNhapSinhVienForm()
        {
            themsinhvien f = new themsinhvien();
            if (f.ShowDialog() == DialogResult.OK)
            {
               
                int stt = dgvSinhVien.Rows.Count + 1;
                dgvSinhVien.Rows.Add(stt, f.MSSV, f.HoTen, f.Khoa, f.DiemTB);
            }
        }
    }
}
