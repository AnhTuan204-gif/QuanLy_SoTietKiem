using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_SoTietKiem.DTO
{
    public class SoTietKiemDTO
    {
        public int MaSo { get; set; }
        public int MaKH { get; set; }
        public string HoTen { get; set; } 
        public int MaLoai { get; set; }
        public string TenLoai { get; set; } 
        public DateTime NgayMo { get; set; }
        public int? KyHan { get; set; }
        public decimal SoTienGoc { get; set; }
        public string TrangThai { get; set; }
        public float LaiSuatCoBan { get; set; }
        public DateTime? NgayDaoHan { get; set; }

        
        public decimal LaiDuKien { get; set; }
        public decimal TongSoTienCuoiKy { get; set; }

        
        public SoTietKiemDTO(int maSo, int maKH, string tenKH, int maLoai, string tenLoai, DateTime ngayMo, int? kyHan, decimal soTienGoc, string trangThai, DateTime ngayDaoHan)
        {
            MaSo = maSo;
            MaKH = maKH;
            HoTen = tenKH; 
            MaLoai = maLoai;
            TenLoai = tenLoai; 
            NgayMo = ngayMo;
            KyHan = kyHan;
            SoTienGoc = soTienGoc;
            TrangThai = trangThai;
            NgayDaoHan = ngayDaoHan; 

        }

        
        public SoTietKiemDTO(int maSo, int maKH, string tenKH, int maLoai, decimal soTienGoc)
        {
            MaSo = maSo;
            MaKH = maKH;
            HoTen = tenKH; 
            MaLoai = maLoai;
            SoTienGoc = soTienGoc;
        }

        public SoTietKiemDTO(int maSo, int maKH, DateTime? ngaMo, int maLoai, decimal soTienGoc, float laiSuatCB, int kyHan, string trangThai)
        {
            MaSo = maSo;
            SoTienGoc = soTienGoc;
            NgayMo = ngaMo ?? DateTime.Now; 
            LaiSuatCoBan = laiSuatCB;
            KyHan = kyHan;
            TrangThai = trangThai;
        }

        
        public SoTietKiemDTO() { }
    }
}
