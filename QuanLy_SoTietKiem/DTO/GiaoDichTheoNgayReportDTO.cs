using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_SoTietKiem.DTO
{
    public class GiaoDichTheoNgayReportDTO
    {
        public int MaGD { get; set; }
        public string LoaiGiaoDich { get; set; }
        public decimal SoTien { get; set; }
        public DateTime NgayGD { get; set; }
        public float? LaiSuatApDung { get; set; } 
        public string GhiChu { get; set; }
        public string HoTenKH { get; set; } 
        public string CMND_CCCD { get; set; } 
        public string TenNhanVien { get; set; } 
        public int MaSo { get; set; } 
        public string TenLoaiSo { get; set; } 
       

        public GiaoDichTheoNgayReportDTO(int maGD, string loaiGiaoDich, decimal soTien, DateTime ngayGD, float? laiSuatApDung, string ghiChu, string hoTenKH, string cMND_CCCD, string tenNhanVien, int maSo, string tenLoaiSo)
        {
            MaGD = maGD;
            LoaiGiaoDich = loaiGiaoDich;
            SoTien = soTien;
            NgayGD = ngayGD;
            LaiSuatApDung = laiSuatApDung;
            GhiChu = ghiChu;
            HoTenKH = hoTenKH;
            CMND_CCCD = cMND_CCCD;
            TenNhanVien = tenNhanVien;
            MaSo = maSo;
            TenLoaiSo = tenLoaiSo;
        }


        
        public GiaoDichTheoNgayReportDTO() { }
    }

}
