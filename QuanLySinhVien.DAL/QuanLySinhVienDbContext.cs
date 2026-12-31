using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<Khoa> Khoas => Set<Khoa>();
        public DbSet<SinhVien> SinhViens => Set<SinhVien>();

        public QuanLySinhVienDbContext()
        {
        }

        public QuanLySinhVienDbContext(DbContextOptions<QuanLySinhVienDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVien;Trusted_Connection=True;TrustServerCertificate=True;",
                    sql => sql.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(3),
                        errorNumbersToAdd: null));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Khoa>(entity =>
            {
                entity.ToTable("Khoa");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TenKhoa).HasMaxLength(150).IsRequired();
            });

            modelBuilder.Entity<SinhVien>(entity =>
            {
                entity.ToTable("SinhVien");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MaSV).HasMaxLength(30).IsRequired();
                entity.Property(e => e.HoTen).HasMaxLength(150).IsRequired();
                entity.Property(e => e.GioiTinh).HasMaxLength(20).IsRequired();

                entity.HasOne(e => e.Khoa)
                    .WithMany(k => k.SinhViens)
                    .HasForeignKey(e => e.KhoaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}