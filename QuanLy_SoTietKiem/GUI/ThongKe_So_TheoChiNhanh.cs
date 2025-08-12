using Microsoft.Reporting.WinForms;
using QuanLy_SoTietKiem.BLL;
using QuanLy_SoTietKiem.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization; 

namespace QuanLy_SoTietKiem.GUI
{
    public partial class ThongKe_So_TheoChiNhanh: Form
    {
        public ThongKe_So_TheoChiNhanh()
        {
            InitializeComponent();
        }

        private void ThongKe_So_TheoChiNhanh_Load(object sender, EventArgs e)
        {
            LoadReport(); 
        }

        private void LoadReport()
        {
            try
            {
                
                List<SoTheoChiNhanhReportDTO> reportData = SoTietKiemBLL.GetSoTheoChiNhanh();

                
                reportViewer1.LocalReport.DataSources.Clear(); 
                reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLy_SoTietKiem.Reports.ThongKe_BaoCao.SoTheoChiNhanhReport.rdlc"; 

                ReportDataSource rds = new ReportDataSource("DataSet_SoTheoChiNhanh", reportData);
                reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.RefreshReport(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
