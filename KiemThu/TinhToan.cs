using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiemThu
{
    public static class TinhToan
    {
        public static long TinhTongTu1Den1000(int[] mangsoNguyen)
        {
            if(mangsoNguyen == null)
            {
                throw new ArgumentNullException(nameof(mangsoNguyen), "Mảng số nguyên không được phép là null.");
            }
            long tong = 0;
            foreach (int so in mangsoNguyen)
            {
                if (so >= 1 && so <= 1000)
                {
                    tong += so;
                }
            }
            return tong;
        }
    }
}
