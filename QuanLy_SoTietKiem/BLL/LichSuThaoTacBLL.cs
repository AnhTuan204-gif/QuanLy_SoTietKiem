using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QuanLy_SoTietKiem.DTO;
using QuanLy_SoTietKiem.DAL;

namespace QuanLy_SoTietKiem.BLL
{
    public class LichSuThaoTacBLL
    {
        
        public static List<LichSuThaoTacDTO> LayDanhSachLichSuThaoTac(string thuTuThoiGian = "DESC")
        {
            return LichSuThaoTacDTODAL.LayDanhSachLichSuThaoTac(thuTuThoiGian);
        }

        
        public static bool ThemLichSuThaoTac(LichSuThaoTacDTO lichSu)
        {
            return LichSuThaoTacDTODAL.ThemLichSuThaoTac(lichSu);
        }

        
        public static List<LichSuThaoTacDTO> LocLichSuTheoThoiGian(DateTime fromDate, DateTime toDate)
        {
            return LichSuThaoTacDTODAL.LocLichSuTheoThoiGian(fromDate, toDate);
        }

        
        public static List<LichSuThaoTacDTO> LocLichSuTheoThaoTac(string thaoTac)
        {
            return LichSuThaoTacDTODAL.LocLichSuTheoThaoTac(thaoTac);
        }
    }
}
