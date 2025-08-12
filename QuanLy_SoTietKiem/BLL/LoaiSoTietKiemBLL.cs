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
    public class LoaiSoTietKiemBLL
    {
        
        public static List<LoaiSoTietKiemDTO> GetAllLoaiSoTietKiem()
        {
            return LoaiSoTietKiemDAL.GetAllLoaiSoTietKiem();
        }

        
        public static List<LoaiSoTietKiemDTO> SearchLoaiSoTietKiemByName(string tenLoai)
        {
            return LoaiSoTietKiemDAL.SearchLoaiSoTietKiemByName(tenLoai);
        }

        
        public static bool AddLoaiSoTietKiem(LoaiSoTietKiemDTO loaiSoTietKiem)
        {
            return LoaiSoTietKiemDAL.AddLoaiSoTietKiem(loaiSoTietKiem);
        }

        
        public static bool UpdateLoaiSoTietKiem(LoaiSoTietKiemDTO loaiSoTietKiem)
        {
            return LoaiSoTietKiemDAL.UpdateLoaiSoTietKiem(loaiSoTietKiem);
        }

        
        public static bool DeleteLoaiSoTietKiem(int maLoai)
        {
            
            if (SoTietKiemBLL.KiemTraSoTietKiemByMaLoai(maLoai)) 
            {
                MessageBox.Show("Không thể xóa loại sổ tiết kiệm này vì có sổ tiết kiệm đang sử dụng nó.", "Lỗi xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false; 
            }

            
            return LoaiSoTietKiemDAL.DeleteLoaiSoTietKiem(maLoai);
        }

        
        public static string GetTenLoaiByMaLoai(int maLoai)
        {
            return LoaiSoTietKiemDAL.GetTenLoaiByMaLoai(maLoai);
        }

        
        public static LoaiSoTietKiemDTO GetLoaiSoTietKiemById(int maLoai)
        {
            return LoaiSoTietKiemDAL.GetLoaiSoTietKiemById(maLoai);
        }

        
        public static float GetLaiSuatByMaLoai(int maLoai)
        {
            return LoaiSoTietKiemDAL.GetLaiSuatByMaLoai(maLoai);
        }

        
        public static float GetPhiRutTruocHanByMaLoai(int maLoai)
        {
            return LoaiSoTietKiemDAL.GetPhiRutTruocHanByMaLoai(maLoai);
        }
    }
}
