using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QuanLy_SoTietKiem.DTO;
using QuanLy_SoTietKiem.DAL;
using System.Windows.Forms;

namespace QuanLy_SoTietKiem.BLL
{
    public class SoTietKiemBLL
    {
        
        public static List<SoTietKiemDTO> GetSoTietKiemByMaLoai(int maLoai)
        {
            return SoTietKiemDAL.GetSoTietKiemByMaLoai(maLoai);
        }

        
        public static List<SoTietKiemDTO> GetAllSoTietKiem()
        {
            return SoTietKiemDAL.GetAllSoTietKiem();
        }

        
        public static List<SoTietKiemDTO> SearchHoTenKhachHang(string hoTen)
        {
            return SoTietKiemDAL.SearchSoTietKiemByHoTen(hoTen);
        }

        
        public static bool AddSoTietKiem(SoTietKiemDTO soTietKiem)
        {
            return SoTietKiemDAL.AddSoTietKiem(soTietKiem);
        }

        
        public static bool UpdateSoTietKiem(SoTietKiemDTO soTietKiem)
        {
            return SoTietKiemDAL.UpdateSoTietKiem(soTietKiem);
        }

        

        public static bool DeleteSoTietKiem(int maSo)
        {
            
            if (GiaoDichTietKiemBLL.KiemTraGiaoDichCuaSoTietKiem(maSo)) 
            {
                MessageBox.Show("Không thể xóa sổ tiết kiệm này vì đã có các giao dịch phát sinh. Vui lòng tất toán và đóng sổ nếu cần.", "Lỗi xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false; 
            }

            
            return SoTietKiemDAL.DeleteSoTietKiem(maSo);
        }

        
        public static int GetMaxMaSo()
        {
            return SoTietKiemDAL.GetMaxMaSo() ?? 0;
        }

        
        public static List<SoTietKiemDTO> GetSoTietKiemByMaKH(int maKH)
        {
            return SoTietKiemDAL.GetSoTietKiemByMaKH(maKH);
        }

        
        public static List<SoTietKiemDTO> GetSoTietKiemByCCCDKH(string cccd)
        {
            return SoTietKiemDAL.GetSoTietKiemByCCCDKH(cccd);
        }

        
        public static void CapNhatTrangThaiSoTietKiem(int maKH, string trangThai)
        {
            SoTietKiemDAL.CapNhatTrangThaiSoTietKiem(maKH, trangThai);
        }

        
        public static void UpdateTrangThaiSoTietKiem(int maSo, string trangThai)
        {
            SoTietKiemDAL.UpdateTrangThaiSoTietKiem(maSo, trangThai);
        }

        
        public static void CapNhatSoTienGoc(int maSo, decimal soTienGoc)
        {
            SoTietKiemDAL.CapNhatSoTienGoc(maSo, soTienGoc);
        }

        
        public static void CapNhatSoTienGocKhiRut(int maSo, decimal soTienGoc)
        {
            SoTietKiemDAL.CapNhatSoTienGocKhiRut(maSo, soTienGoc);
        }

        
        public static List<int> CapNhatSoDaoHan()
        {
            return SoTietKiemDAL.CapNhatSoDaoHan();
        }

        
        public static SoTietKiemDTO GetSoTietKiemChiTiet(int maSo)
        {
            return SoTietKiemDAL.GetSoTietKiemChiTiet(maSo);
        }

        
        public static void CapNhatNgayMo(int maSo)
        {
            SoTietKiemDAL.CapNhatNgayMo(maSo);
        }

        
        public static SoTietKiemDTO GetSoTietKiemInfoForCalculation(int maSo)
        {
            return SoTietKiemDAL.GetSoTietKiemInfoForCalculation(maSo);
        }

        
        public static SoTietKiemDTO TinhLaiDuKien(int maSo, DateTime ngayTinhToan, decimal soTien)
        {
            return SoTietKiemDAL.TinhLaiDuKien(maSo, ngayTinhToan, soTien);
        }

        
        public static bool KiemTraSoTietKiemCuaKhachHang(int maKH)
        {
            return SoTietKiemDAL.CountSoTietKiemByMaKH(maKH) > 0;
        }

        
        public static bool KiemTraSoTietKiemByMaLoai(int maLoai)
        {
            return SoTietKiemDAL.CountSoTietKiemByMaLoai(maLoai) > 0;
        }

        
        public static List<SoTheoChiNhanhReportDTO> GetSoTheoChiNhanh()
        {
            return SoTietKiemDAL.GetSoTheoChiNhanh();
        }

        
        public static decimal TinhPhiPhatRutTruocHan(decimal soTienRut, float phiPhat)
        {
            return SoTietKiemDAL.TinhPhiPhatRutTruocHan(soTienRut, phiPhat);
        }
    }
}
