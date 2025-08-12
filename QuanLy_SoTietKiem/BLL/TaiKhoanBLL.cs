using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QuanLy_SoTietKiem.DAL;
using QuanLy_SoTietKiem.Utils;
using QuanLy_SoTietKiem.DTO;

namespace QuanLy_SoTietKiem.BLL
{
    public class TaiKhoanBLL
    {
         
        public static bool DangNhap(string tenDN, string matKhauGoc)
        {
            string matKhauMaHoa = MaHoa.MaHoaMD5(matKhauGoc);
            return TaiKhoanDAL.KiemTraDangNhap(tenDN, matKhauMaHoa);
        }

        
        public static TaiKhoanDTO DangNhapLayThongTin(string tenDN, string matKhauGoc)
        {
            string matKhauMaHoa = MaHoa.MaHoaMD5(matKhauGoc);
            return TaiKhoanDAL.LayThongTinDangNhap(tenDN, matKhauMaHoa);
        }

        
        public static bool CapNhatMatKhau(string tenDN, string matKhauMoiMaHoa)
        {
            return TaiKhoanDAL.CapNhatMatKhauTheoTenDangNhap(tenDN, matKhauMoiMaHoa);
        }

        
        public static List<TaiKhoanDTO> LayDanhSachTaiKhoan()
        {
            return TaiKhoanDAL.GetAllTaiKhoan();
        }

        
        public static List<TaiKhoanDTO> TimKiemTaiKhoan(string tenDangNhap)
        {
            return TaiKhoanDAL.SearchTaiKhoanByTenDangNhap(tenDangNhap);
        }

        
        public static bool KiemTraTenDangNhapTonTai(string tenDangNhap)
        {
            return TaiKhoanDAL.GetTaiKhoanByTenDN(tenDangNhap);
        }

        
        public static bool TenDN_Edit(string tenDangNhap, string oldTenDangNhap)
        {
            return TaiKhoanDAL.TenDN_Edit(tenDangNhap, oldTenDangNhap);
        }

        
        public static bool ThemTaiKhoan(TaiKhoanDTO taiKhoan)
        {
            
            taiKhoan.MatKhau = MaHoa.MaHoaMD5(taiKhoan.MatKhau);
            return TaiKhoanDAL.ThemTaiKhoan(taiKhoan);
        }

        
        public static bool SuaTaiKhoan(TaiKhoanDTO taiKhoan)
        {
            return TaiKhoanDAL.SuaTaiKhoan(taiKhoan);
        }

        
        public static bool XoaTaiKhoan(int maTaiKhoan)
        {
            return TaiKhoanDAL.XoaTaiKhoan(maTaiKhoan);
        }

        
        public void GetMaNVByMaTaiKhoan(int maTaiKhoan)
        {
            TaiKhoanDAL.GetMaNVByMaTaiKhoan(maTaiKhoan);
        }

        
        public static bool KiemTraTaiKhoanCuaNhanVien(int maNV)
        {
            return TaiKhoanDAL.CountTaiKhoanByMaNV(maNV) > 0;
        }
    }
}
