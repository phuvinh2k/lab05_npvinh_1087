using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class KhoaBLL
    {
        private readonly KhoaDAL khoaDAL = new KhoaDAL();

        public List<Khoa> LayDanhSach() => khoaDAL.LayDanhSach();

        public Khoa? LayTheoId(int id) => khoaDAL.LayTheoId(id);

        private void ValidateDuLieu(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
        {
            if (string.IsNullOrWhiteSpace(tenKhoa))
                throw new Exception("Tên khoa không được để trống.");

            if (namThanhLap.HasValue && (namThanhLap.Value < 1900 || namThanhLap.Value > DateTime.Now.Year))
                throw new Exception($"Năm thành lập phải từ 1900 đến {DateTime.Now.Year}.");

            if (tongSoGiangVien.HasValue && tongSoGiangVien.Value < 0)
                throw new Exception("Tổng số giảng viên không được là số âm.");
        }

        public void ThemMoi(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
        {
            ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);
            string ten = tenKhoa.Trim();
            if (khoaDAL.KiemTraTrungTen(ten))
                throw new Exception("Tên khoa đã tồn tại.");

            khoaDAL.ThemMoi(new Khoa
            {
                TenKhoa = ten,
                NamThanhLap = namThanhLap,
                TongSoGiangVien = tongSoGiangVien
            });
        }

        public void CapNhat(int id, string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
        {
            ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);
            string ten = tenKhoa.Trim();
            if (khoaDAL.KiemTraTrungTen(ten, id))
                throw new Exception("Tên khoa đã tồn tại.");

            khoaDAL.CapNhat(new Khoa
            {
                Id = id,
                TenKhoa = ten,
                NamThanhLap = namThanhLap,
                TongSoGiangVien = tongSoGiangVien
            });
        }

        public void Xoa(int id)
        {
            int soSV = khoaDAL.DemSoSinhVienThuocKhoa(id);
            if (soSV > 0)
                throw new Exception($"Không thể xóa khoa vì hiện còn {soSV} sinh viên.");
            khoaDAL.Xoa(id);
        }
    }
}