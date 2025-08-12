using QuanLy_SoTietKiem.DAL;
using QuanLy_SoTietKiem.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_SoTietKiem.BLL
{
    public class NhanVienBLL
    {
        
        public static List<NhanVienDTO> GetNhanVienByMaCN(string maCN)
        {
            return NhanVienDAL.GetNhanVienByMaCN(maCN);
        }

        
        public static string GetHoTenByMaNV(int maNV)
        {
            return NhanVienDAL.GetHoTenByMaNV(maNV);
        }

        
        public static List<NhanVienDTO> GetAllNhanVien()
        {
            return NhanVienDAL.GetAllNhanVien();
        }

        
        public static List<NhanVienDTO> GetNhanVienChuaCoTaiKhoan()
        {
            return NhanVienDAL.GetNhanVienChuaCoTaiKhoan();
        }

        
        public static bool AddNhanVien(NhanVienDTO nv)
        {
            return NhanVienDAL.AddNhanVien(nv);
        }

        
        public static bool GetNhanVienBySDT(string dienThoai)
        {
            return NhanVienDAL.GetNhanVienBySDT(dienThoai);
        }

        
        public static bool DienThoai_Edit(string dienThoai, string oldDienThoai)
        {
            return NhanVienDAL.DienThoai_Edit(dienThoai, oldDienThoai);
        }

        
        public static bool GetNhanVienByCMND_CCCD(string CMND_CCCD)
        {
            return NhanVienDAL.GetNhanVienByCMND_CCCD(CMND_CCCD);
        }

        
        public static bool CMND_CCCD_Edit(string CMND_CCCD, string oldCMND_CCCD)
        {
            return NhanVienDAL.CMND_CCCD_Edit(CMND_CCCD, oldCMND_CCCD);
        }

        
        public static bool GetNhanVienByEmail(string email)
        {
            return NhanVienDAL.GetNhanVienByEmail(email);
        }

        
        public static bool Email_Edit(string email, string oldEmail)
        {
            return NhanVienDAL.Email_Edit(email, oldEmail);
        }

        
        public static bool EditNhanVien(NhanVienDTO nv)
        {
            return NhanVienDAL.Update(nv);
        }

        
        public static List<NhanVienDTO> SearchNhanVien(string keyword)
        {
            return NhanVienDAL.SearchNhanVienByName(keyword);
        }

        
        public static bool DeleteNhanVien(int maNV)
        {
            return NhanVienDAL.DeleteNhanVien(maNV);
        }

        
        public static List<NhanVienDTO> GetNhanVienForReport()
        {
            return NhanVienDAL.GetNhanVienForReport();
        }
    }
}
