using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QuanLy_SoTietKiem.DTO;
using QuanLy_SoTietKiem.DAL;
using QuanLy_SoTietKiem.Utils;
using System.Data.SqlClient;
using System.Data;

namespace QuanLy_SoTietKiem.BLL
{
    public class GiaoDichTietKiemBLL
    {
        
        public static List<GiaoDichTietKiemDTO> GetGiaoDichGuiTien()
        {
            return GiaoDichTietKiemDAL.GetGiaoDichGuiTien();
        }

        
        public static bool ThemGiaoDich(GiaoDichTietKiemDTO giaoDich)
        {
            return GiaoDichTietKiemDAL.ThemGiaoDich(giaoDich);
        }

        
        public static int GetMaxMaGD()
        {
             return GiaoDichTietKiemDAL.GetMaxMaGD() ?? 0;
        }

        
        public static List<GiaoDichTietKiemDTO> SearchGiaoDichByType(string loaiGiaoDich)
        {
            return GiaoDichTietKiemDAL.SearchGiaoDichByType(loaiGiaoDich);
        }

        
        public static bool KiemTraGiaoDichCuaNhanVien(int maNV)
        {
            return GiaoDichTietKiemDAL.CountGiaoDichByMaNV(maNV) > 0;
        }

        
        public static bool KiemTraGiaoDichCuaSoTietKiem(int maSo)
        {
            return GiaoDichTietKiemDAL.CountGiaoDichByMaSo(maSo) > 0;
        }

        
        public static GiaoDichTietKiemDTO GetGiaoDichByMaGD(int maSo)
        {
            return GiaoDichTietKiemDAL.GetGiaoDichByMaGD(maSo);
        }

        
        public static RutTienReportDTO GetRutTienReportDataBasic(int maGD)
        {
            return GiaoDichTietKiemDAL.GetRutTienReportDataBasic(maGD);
        }

        
        public static List<GiaoDichTheoNgayReportDTO> GetGiaoDichTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return GiaoDichTietKiemDAL.GetGiaoDichTheoNgay(tuNgay, denNgay);
        }

        /// <summary>
        /// Lấy dữ liệu tổng hợp tiền gửi trong một khoảng thời gian.
        /// </summary>
        /// <param name="startDate">Ngày bắt đầu.</param>
        /// <param name="endDate">Ngày kết thúc.</param>
        /// <returns>Danh sách các đối tượng TongHopTienGuiReportDTO.</returns>
        public static List<TongHopTienGuiReportDTO> GetTongHopTienGui(DateTime startDate, DateTime endDate)
        {
            return GiaoDichTietKiemDAL.GetTongHopTienGui(startDate, endDate);
        }
    }
}
