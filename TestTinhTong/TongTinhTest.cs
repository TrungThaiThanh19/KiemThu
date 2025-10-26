using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTinhTong
{
    [TestFixture]
    public class TongTinhTest
    {
        [Test]
        public void MangToanGiaTriNhoHon1_TraVe0()
        {
            int[] mangsoNguyen = new int[] { -5, -10, 0 };
            long ketqua = KiemThu.TinhToan.TinhTongTu1Den1000(mangsoNguyen);
            Assert.AreEqual(0, ketqua);
        }
        [Test]
        public void MangToanGiaTriLonHon1000_TraVe0()
        {
            int[] mangsoNguyen = new int[] { 1001, 1500, 2000 };
            long ketqua = KiemThu.TinhToan.TinhTongTu1Den1000(mangsoNguyen);
            Assert.AreEqual(0, ketqua);
        }
        [Test]
        public void MangGiaTriHopLe_TraVeTongDung()
        {
            int[] mangsoNguyen = new int[] { 100, 200, 300, 400, 500 };
            long ketqua = KiemThu.TinhToan.TinhTongTu1Den1000(mangsoNguyen);
            Assert.AreEqual(1500, ketqua);
        }
        [Test]
        // Kiem Thu Bien
        public void GiaTri1_DuocTinhVaoTong()
        {
            int[] mang = { 1 };
            Assert.AreEqual(1, KiemThu.TinhToan.TinhTongTu1Den1000(mang));
        }
        [Test]
        public void GiaTri1000_DuocTinhVaoTong()
        {
            int[] mang = { 1000 };
            Assert.AreEqual(1000, KiemThu.TinhToan.TinhTongTu1Den1000(mang));
        }
        [Test]
        public void GiaTri10001_khongDuocTinhVaoTong()
        {
            int[] mang = { 1001 };
            Assert.AreEqual(0, KiemThu.TinhToan.TinhTongTu1Den1000(mang));
        }
    }
}
