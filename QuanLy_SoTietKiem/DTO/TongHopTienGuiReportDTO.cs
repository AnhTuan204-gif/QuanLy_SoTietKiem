using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_SoTietKiem.DTO
{
    public class TongHopTienGuiReportDTO
    {
        public DateTime NgayGiaoDich { get; set; } 
        public string LoaiGiaoDich { get; set; } 
        public decimal TongTien { get; set; } 
        public int SoLuongGiaoDich { get; set; }
    }
}