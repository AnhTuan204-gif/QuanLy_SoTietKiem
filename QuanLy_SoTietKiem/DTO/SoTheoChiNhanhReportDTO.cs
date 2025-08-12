using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_SoTietKiem.DTO
{
    public class SoTheoChiNhanhReportDTO
    {
        public int MaCN { get; set; }
        public string TenChiNhanh { get; set; }
        public string NguoiQuanLy { get; set; } 
        public int TongSoSo { get; set; } 
        public decimal TongSoTienGoc { get; set; } 

        public SoTheoChiNhanhReportDTO(int maCN, string tenChiNhanh, string nguoiQuanLy, int tongSoSo, decimal tongSoTienGoc)
        {
            MaCN = maCN;
            TenChiNhanh = tenChiNhanh;
            NguoiQuanLy = nguoiQuanLy;
            TongSoSo = tongSoSo;
            TongSoTienGoc = tongSoTienGoc;
        }

        public SoTheoChiNhanhReportDTO() { }
    }
}
