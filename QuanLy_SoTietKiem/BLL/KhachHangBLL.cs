using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QuanLy_SoTietKiem.DTO;
using QuanLy_SoTietKiem.DAL;

namespace QuanLy_SoTietKiem.BLL
{
    public class KhachHangBLL
    {
        
        public static List<KhachHangDTO> GetAllKhachHang()
        {
            return KhachHangDAL.GetALlKhachHang();
        }

        
        public static List<KhachHangDTO> SearchKhachHangByName(string name)
        {
            return KhachHangDAL.SearchKhachHangByName(name);
        }

        
        public static bool GetKhachHangBySDT(string dienThoai)
        {
            return KhachHangDAL.GetKhachHangBySDT(dienThoai);
        }

        
        public static bool DienThoai_Edit(string dienThoai, string oldDienThoai)
        {
            return KhachHangDAL.DienThoai_Edit(dienThoai, oldDienThoai);
        }

        
        public static bool GetKhachHangByCMND_CCCD(string CMND_CCCD)
        {
            return KhachHangDAL.GetKhachHangByCMND_CCCD(CMND_CCCD);
        }

        
        public static bool CMND_CCCD_Edit(string CMND_CCCD, string oldCMND_CCCD)
        {
            return KhachHangDAL.CMND_CCCD_Edit(CMND_CCCD, oldCMND_CCCD);
        }

        
        public static bool GetKhachHangByEmail(string email)
        {
            return KhachHangDAL.GetKhachHangByEmail(email);
        }

        
        public static bool Email_Edit(string email, string oldEmail)
        {
            return KhachHangDAL.Email_Edit(email, oldEmail);
        }

        
        public static bool AddKhachHang(KhachHangDTO kh)
        {
            return KhachHangDAL.AddKhachHang(kh);
        }

        
        public static bool UpdateKhachHang(KhachHangDTO kh)
        {
            return KhachHangDAL.UpdateKhachHang(kh);
        }

        
        public static bool DeleteKhachHang(int maKH)
        {
            return KhachHangDAL.DeleteKhachHang(maKH);
        }

        
        public static List<KhachHangDTO> GetKhachHangBySoTietKiem()
        {
            return KhachHangDAL.GetKhachHangBySoTietKiem();
        }

        
        public static List<KhachHangDTO> SearchKhachHangByNameAndSoTietKiem(string name)
        {
            return KhachHangDAL.SearchKhachHangByNameAndSoTietKiem(name);
        }

        
        public static string GetEmailByMaKH(int maKH)
        {
            return KhachHangDAL.GetEmailByMaKH(maKH);
        }
    }
}
