using System;
using System.Collections.Generic;
using System.Linq;
using KiemThu;

namespace KiemThu.Service
{
    public class SinhVienService
    {
        private readonly List<SinhVien> _sinhViens;

        public SinhVienService()
        {
            _sinhViens = new List<SinhVien>();
        }

        public SinhVienService(IEnumerable<SinhVien> initial)
        {
            _sinhViens = initial?.ToList() ?? new List<SinhVien>();
        }

        // Lấy danh sách hiện tại (hữu ích cho kiểm thử)
        public IReadOnlyList<SinhVien> GetAll() => _sinhViens.AsReadOnly();

        // Thêm sinh viên (hữu ích để thiết lập dữ liệu trước khi sửa)
        public bool ThemSinhVien(SinhVien sv)
        {
            if (sv == null || string.IsNullOrWhiteSpace(sv.MaSV))
                return false;
            if (_sinhViens.Any(x => x.MaSV == sv.MaSV))
                return false; // đã tồn tại
            _sinhViens.Add(sv);
            return true;
        }

        // Hàm sửa theo MaSV: không cho đổi MaSV, chỉ cập nhật các trường còn lại.
        // Validate:
        //  - maSV và updatedSinhVien khác null/empty
        //  - các trường chuỗi không được để trống
        //  - DiemTrungBinh phải trong [0, 10]
        //  - Tuoi và KyHoc > 0
        public bool SuaSinhVien(string maSV, SinhVien updatedSinhVien)
        {
            if (string.IsNullOrWhiteSpace(maSV) || updatedSinhVien == null)
                return false;

            // Validate các trường chuỗi không được để trống
            if (string.IsNullOrWhiteSpace(updatedSinhVien.MaSV) ||
                string.IsNullOrWhiteSpace(updatedSinhVien.Ten) ||
                string.IsNullOrWhiteSpace(updatedSinhVien.ChuyenNganh))
            {
                return false;
            }

            // Validate DiemTrungBinh trong [0,10]
            if (updatedSinhVien.DiemTrungBinh < 0f || updatedSinhVien.DiemTrungBinh > 10f)
                return false;

            // Validate tuổi và kỳ học > 0
            if (updatedSinhVien.Tuoi <= 0 || updatedSinhVien.KyHoc <= 0)
                return false;

            var existing = _sinhViens.FirstOrDefault(x => x.MaSV == maSV);
            if (existing == null)
                return false;

            // Không cho phép đổi MaSV; chỉ cập nhật các thuộc tính khác.
            existing.Ten = updatedSinhVien.Ten;
            existing.Tuoi = updatedSinhVien.Tuoi;
            existing.DiemTrungBinh = updatedSinhVien.DiemTrungBinh;
            existing.KyHoc = updatedSinhVien.KyHoc;
            existing.ChuyenNganh = updatedSinhVien.ChuyenNganh;

            return true;
        }

        // Xóa theo MaSV
        public bool XoaSinhVien(string maSV)
        {
            var existing = _sinhViens.FirstOrDefault(x => x.MaSV == maSV);
            if (existing == null) return false;
            return _sinhViens.Remove(existing);
        }
    }
}