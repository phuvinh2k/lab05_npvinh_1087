using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class KhoaDAL
    {
        public List<Khoa> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas.OrderBy(k => k.TenKhoa).ToList();
        }

        public Khoa? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas.FirstOrDefault(k => k.Id == id);
        }

        public bool KiemTraTrungTen(string tenKhoa, int? idLoaiTru = null)
        {
            using var db = new QuanLySinhVienDbContext();
            string ten = tenKhoa.Trim().ToLower();
            return db.Khoas.Any(k => k.TenKhoa.ToLower() == ten && (!idLoaiTru.HasValue || k.Id != idLoaiTru.Value));
        }

        public void ThemMoi(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        public void CapNhat(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            var k = db.Khoas.FirstOrDefault(x => x.Id == khoa.Id);
            if (k == null) throw new Exception("Không tìm thấy khoa.");
            k.TenKhoa = khoa.TenKhoa;
            k.NamThanhLap = khoa.NamThanhLap;
            k.TongSoGiangVien = khoa.TongSoGiangVien;
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var k = db.Khoas.FirstOrDefault(x => x.Id == id);
            if (k == null) return;
            db.Khoas.Remove(k);
            db.SaveChanges();
        }

        public int DemSoSinhVienThuocKhoa(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Count(sv => sv.KhoaId == khoaId);
        }
    }
}