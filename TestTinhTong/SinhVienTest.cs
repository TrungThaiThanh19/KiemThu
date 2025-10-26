using NUnit.Framework;
using KiemThu;
using KiemThu.Service;
using System.Linq;

namespace TestTinhTong
{
    [TestFixture]
    public class SinhVienServiceSuaTests
    {
        private SinhVienService _service;

        [SetUp]
        public void SetUp()
        {
            var initial = new[]
            {
                new SinhVien
                {
                    MaSV = "SV01",
                    Ten = "Nguyen Van A",
                    Tuoi = 20,
                    DiemTrungBinh = 6.0f,
                    KyHoc = 3,
                    ChuyenNganh = "CNTT"
                }
            };
            _service = new SinhVienService(initial);
        }

        private static SinhVien MakeUpdated(float score, string ten = "Le Van B", string chuyenNganh = "MatMa")
        {
            return new SinhVien
            {
                MaSV = "SV01", // MaSV của object updated (không được phép đổi trên method Sua)
                Ten = ten,
                Tuoi = 21,
                DiemTrungBinh = score,
                KyHoc = 4,
                ChuyenNganh = chuyenNganh
            };
        }

        // 1) Phân vùng tương đương: giá trị hợp lệ giữa 0 và 10
        [Test]
        public void Sua_GiaTriHopLeGiuaPhamVi_CapNhatThanhCong()
        {
            var updated = MakeUpdated(5.5f);
            Assert.IsTrue(_service.SuaSinhVien("SV01", updated));
            var sv = _service.GetAll().First(s => s.MaSV == "SV01");
            Assert.AreEqual(5.5f, sv.DiemTrungBinh);
        }

        // 2) Biên: 0 là hợp lệ
        [Test]
        public void Sua_GiaTriTaiBienDuoi0_Bang0_CapNhatThanhCong()
        {
            var updated = MakeUpdated(0f);
            Assert.IsTrue(_service.SuaSinhVien("SV01", updated));
            var sv = _service.GetAll().First(s => s.MaSV == "SV01");
            Assert.AreEqual(0f, sv.DiemTrungBinh);
        }

        // 3) Biên: 10 là hợp lệ
        [Test]
        public void Sua_GiaTriTaiBienTren10_Bang10_CapNhatThanhCong()
        {
            var updated = MakeUpdated(10f);
            Assert.IsTrue(_service.SuaSinhVien("SV01", updated));
            var sv = _service.GetAll().First(s => s.MaSV == "SV01");
            Assert.AreEqual(10f, sv.DiemTrungBinh);
        }

        // 4) Ngoài biên: < 0 => không hợp lệ (kỹ thuật biên)
        [Test]
        public void Sua_GiaTriNhoHon0_ThatBaiVaKhongThayDoi()
        {
            var updated = MakeUpdated(-1f);
            Assert.IsFalse(_service.SuaSinhVien("SV01", updated));
            var sv = _service.GetAll().First(s => s.MaSV == "SV01");
            Assert.AreEqual(6.0f, sv.DiemTrungBinh); // giữ nguyên
        }

        // 5) Ngoài biên: > 10 => không hợp lệ (kỹ thuật biên)
        [Test]
        public void Sua_GiaTriLonHon10_ThatBaiVaKhongThayDoi()
        {
            var updated = MakeUpdated(11f);
            Assert.IsFalse(_service.SuaSinhVien("SV01", updated));
            var sv = _service.GetAll().First(s => s.MaSV == "SV01");
            Assert.AreEqual(6.0f, sv.DiemTrungBinh); // giữ nguyên
        }

        // 6) Validate: các trường chuỗi không được để trống (ví dụ: Ten)
        [Test]
        public void Sua_TruongTenTrong_ThatBai()
        {
            var updated = MakeUpdated(7f, ten: "");
            Assert.IsFalse(_service.SuaSinhVien("SV01", updated));
        }

        // 7) Trường hợp MaSV không tồn tại => thất bại
        [Test]
        public void Sua_MaSVKhongTonTai_ThatBai()
        {
            var updated = MakeUpdated(7f);
            Assert.IsFalse(_service.SuaSinhVien("NO_EXIST", updated));
        }
    }
}