using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_SoTietKiem.Utils
{
    public class TienHelper
    {
        private static readonly string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        private static readonly string[] DonViNho = { "", "nghìn", "triệu", "tỷ" };

        public static string DocTienBangChu(decimal soTien)
        {
            if (soTien == 0) return "Không đồng";

            
            string sign = "";
            if (soTien < 0)
            {
                sign = "âm ";
                soTien = Math.Abs(soTien);
            }

            
            string s = ((long)soTien).ToString();
            string ketQua = "";
            int donViIndex = 0; 

            
            int remainder = s.Length % 3;
            if (remainder != 0)
            {
                s = new string('0', 3 - remainder) + s;
            }

            
            for (int i = s.Length - 1; i >= 0; i -= 3)
            {
                if (i - 2 < 0) break; 

                string group = s.Substring(i - 2, 3); 
                string chuNhom = DocNhom3So(group, donViIndex > 0); 
                if (!string.IsNullOrEmpty(chuNhom) || (donViIndex == 0 && string.IsNullOrEmpty(chuNhom) && s.Length == 3))
                {
                    
                    if (!string.IsNullOrEmpty(chuNhom))
                    {
                        ketQua = chuNhom + (donViIndex > 0 ? " " + DonViNho[donViIndex] : "") + (string.IsNullOrEmpty(ketQua) ? "" : " " + ketQua);
                    }
                    else if (donViIndex > 0 && long.Parse(group) > 0) 
                    {
                        ketQua = DonViNho[donViIndex] + " " + ketQua;
                    }
                }
                donViIndex++;
            }

            ketQua = ketQua.Trim();
            if (string.IsNullOrEmpty(ketQua)) return "Không đồng"; 

            
            ketQua = char.ToUpper(ketQua[0]) + ketQua.Substring(1);
            return sign + ketQua + " đồng";
        }

        /// <summary>
        /// Reads a 3-digit number group (e.g., "123", "050", "007").
        /// </summary>
        /// <param name="group">The 3-digit string group.</param>
        /// <param name="isTrailingGroup">True if this is not the last (rightmost) group of 3 digits in the full number.</param>
        /// <returns>The Vietnamese word representation of the 3-digit group.</returns>
        private static string DocNhom3So(string group, bool isTrailingGroup)
        {
            int tram = int.Parse(group[0].ToString());
            int chuc = int.Parse(group[1].ToString());
            int donVi = int.Parse(group[2].ToString());

            string ketQua = "";
           
            if (tram == 0 && chuc == 0 && donVi == 0)
            {
                return "";
            }

            if (tram != 0)
            {
                ketQua += ChuSo[tram] + " trăm";
            }

            if (chuc == 0)
            {
                if (donVi != 0)
                {
                    if (tram != 0 || isTrailingGroup)
                    {
                        ketQua += " lẻ " + ChuSo[donVi];
                    }
                    else
                    {
                        ketQua += ChuSo[donVi];
                    }
                }
            }
            else if (chuc == 1)
            {
                ketQua += (tram != 0 ? " " : "") + "mười"; 
                if (donVi != 0)
                {
                    ketQua += " " + DocDonVi(donVi, chuc);
                }
            }
            else 
            {
                ketQua += (tram != 0 ? " " : "") + ChuSo[chuc] + " mươi"; 
                if (donVi != 0)
                {
                    ketQua += " " + DocDonVi(donVi, chuc);
                }
            }

            return ketQua.Trim();
        }

        /// <summary>
        /// </summary>
        /// <param name="donVi">The unit digit (0-9).</param>
        /// <param name="chuc">The tens digit (used for special cases).</param>
        /// <returns>The Vietnamese word representation of the unit digit.</returns>
        private static string DocDonVi(int donVi, int chuc = -1)
        {
            if (donVi == 1)
            {
                if (chuc == 0) return "một"; 
                if (chuc >= 2) return "mốt"; 
            }
            if (donVi == 5 && chuc >= 1) 
                return "lăm";
            if (donVi == 0 && chuc != -1) return ""; 
            return ChuSo[donVi];
        }
    }
}