using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_SoTietKiem.DTO
{
    public class RutTienReportDTO
    {
        
        public int MaGD { get; set; }
        public DateTime NgayGD { get; set; }
        public string LoaiGiaoDich { get; set; } = "Rút tiền"; 
        public string PhuongThucRut { get; set; } 
        public string HoTen_NV { get; set; } 

        
        public string HoTen_KH { get; set; } 
        public string CMND_CCCD { get; set; }
        public string DiaChi_KH { get; set; }

        
        public int MaSo { get; set; }
        public string TenLoai { get; set; } 
        public DateTime NgayMo { get; set; }
        public int? KyHan { get; set; }
        public DateTime NgayDaoHan { get; set; } 
        public decimal SoTienGoc { get; set; } 

        
        public decimal SoTienYeuCauRut { get; set; } 
        public decimal LaiThucTe { get; set; } 
        public decimal PhiPhatTruocHan { get; set; } 
        public decimal TongTienThucNhan { get; set; } 
        public string TongTienBangChu { get; set; } 
        public string GhiChuGiaoDich { get; set; }
    }
}
