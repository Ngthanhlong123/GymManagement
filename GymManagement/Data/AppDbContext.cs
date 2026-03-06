using System;
using System.Collections.Generic;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CaLamViec> CaLamViecs { get; set; }

    public virtual DbSet<ChamCongNhanVien> ChamCongNhanViens { get; set; }

    public virtual DbSet<CheckinHoiVien> CheckinHoiViens { get; set; }

    public virtual DbSet<GoiTap> GoiTaps { get; set; }

    public virtual DbSet<HoiVien> HoiViens { get; set; }

    public virtual DbSet<HoiVienGoiTap> HoiVienGoiTaps { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

    public virtual DbSet<LichTap> LichTaps { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-EC1FHSLI;Database=GYM_MANAGEMENT_DB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LichTap>(entity =>
        {
            entity.ToTable("lich_tap");

            entity.HasKey(e => e.idLichTap).HasName("PK__lich_tap__9D73E3B4F48B2003");

            entity.Property(e => e.idLichTap).HasColumnName("id_lich_tap");
            entity.Property(e => e.idHoiVien).HasColumnName("id_hoi_vien");
            entity.Property(e => e.ThoiGianBatDau)
                .HasColumnName("thoi_gian_bat_dau")
                .HasColumnType("datetime");
            entity.Property(e => e.ThoiGianKetThuc)
                .HasColumnName("thoi_gian_ket_thuc")
                .HasColumnType("datetime");
            entity.Property(e => e.GhiChu)
                .HasColumnName("ghi_chu")
                .HasMaxLength(255);
            entity.Property(e => e.TrangThai)
                 .HasColumnName("trang_thai")
                 .HasMaxLength(50);

            entity.HasOne(e => e.HoiVienGoiTap)
                  .WithMany(p => p.LichTaps)
                  .HasForeignKey(d => d.idHoiVien)
                  .HasConstraintName("FK_LICHTAP_HVGT");
        });

        modelBuilder.Entity<CaLamViec>(entity =>
        {
            entity.HasKey(e => e.IdCa).HasName("PK__ca_lam_v__00B7D9082BA702FB");

            entity.ToTable("ca_lam_viec");

            entity.Property(e => e.IdCa).HasColumnName("id_ca");
            entity.Property(e => e.GioBatDau).HasColumnName("gio_bat_dau");
            entity.Property(e => e.GioKetThuc).HasColumnName("gio_ket_thuc");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasColumnName("trang_thai");
            entity.Property(e => e.TenCa)
                .HasMaxLength(50)
                .HasColumnName("ten_ca");
        });

        modelBuilder.Entity<ChamCongNhanVien>(entity =>
        {
            entity.HasKey(e => e.IdChamCong).HasName("PK__cham_con__F3B4F7D1C537AE3A");

            entity.ToTable("cham_cong_nhan_vien");

            entity.HasIndex(e => new { e.IdNhanVien, e.NgayLam }, "uq_ccnv").IsUnique();

            entity.Property(e => e.IdChamCong).HasColumnName("id_cham_cong");
            entity.Property(e => e.IdNhanVien).HasColumnName("id_nhan_vien");
            entity.Property(e => e.NgayLam).HasColumnName("ngay_lam");
            entity.Property(e => e.ThoiGianRa)
                .HasColumnType("datetime")
                .HasColumnName("thoi_gian_ra");
            entity.Property(e => e.ThoiGianVao)
                .HasColumnType("datetime")
                .HasColumnName("thoi_gian_vao");
            entity.Property(e => e.TongGioLam).HasColumnName("tong_gio_lam");

            entity.HasOne(d => d.IdNhanVienNavigation).WithMany(p => p.ChamCongNhanViens)
                .HasForeignKey(d => d.IdNhanVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ccnv_nhanvien");
        });

        modelBuilder.Entity<CheckinHoiVien>(entity =>
        {
            entity.HasKey(e => e.IdCheckin).HasName("PK__checkin___7E2D662EE7DE5817");

            entity.ToTable("checkin_hoi_vien");

            entity.Property(e => e.IdCheckin).HasColumnName("id_checkin");
            entity.Property(e => e.GhiChu).HasColumnName("ghi_chu");
            entity.Property(e => e.IdHoiVien).HasColumnName("id_hoi_vien");
            entity.Property(e => e.ThoiGianCheckin)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("thoi_gian_checkin");

            entity.HasOne(d => d.IdHoiVienNavigation).WithMany(p => p.CheckinHoiViens)
                .HasForeignKey(d => d.IdHoiVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_checkin_hv");
        });

        modelBuilder.Entity<GoiTap>(entity =>
        {
            entity.HasKey(e => e.IdGoiTap).HasName("PK__goi_tap__BB7AC17CC5FC1FFD");

            entity.ToTable("goi_tap");

            entity.Property(e => e.IdGoiTap).HasColumnName("id_goi_tap");
            entity.Property(e => e.GiaTien)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("gia_tien");
            entity.Property(e => e.LoaiGoi)
                .HasMaxLength(30)
                .HasColumnName("loai_goi");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.TenGoi)
                .HasMaxLength(100)
                .HasColumnName("ten_goi");
            entity.Property(e => e.ThoiHanNgay).HasColumnName("thoi_han_ngay");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue(true)
                .HasColumnName("trang_thai");
        });

        modelBuilder.Entity<HoiVien>(entity =>
        {
            entity.HasKey(e => e.IdHoiVien).HasName("PK__hoi_vien__B61085289D6C6562");

            entity.ToTable("hoi_vien");

            entity.HasIndex(e => e.IdNguoiDung, "uq_hv_nguoidung").IsUnique();

            entity.Property(e => e.IdHoiVien).HasColumnName("id_hoi_vien");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(10)
                .HasColumnName("gioi_tinh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.IdNguoiDung).HasColumnName("id_nguoi_dung");
            entity.Property(e => e.NgaySinh).HasColumnName("ngay_sinh");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .HasColumnName("so_dien_thoai");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("HOAT_DONG")
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithOne(p => p.HoiVien)
                .HasForeignKey<HoiVien>(d => d.IdNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_hv_nguoidung");
        });

        modelBuilder.Entity<HoiVienGoiTap>(entity =>
        {
            entity.HasKey(e => e.IdHvgt).HasName("PK__hoi_vien__BC680899B3307087");

            entity.ToTable("hoi_vien_goi_tap");

            entity.Property(e => e.IdHvgt).HasColumnName("id_hvgt");
            entity.Property(e => e.IdGoiTap).HasColumnName("id_goi_tap");
            entity.Property(e => e.IdHoiVien).HasColumnName("id_hoi_vien");
            entity.Property(e => e.NgayBatDau).HasColumnName("ngay_bat_dau");
            entity.Property(e => e.NgayKetThuc).HasColumnName("ngay_ket_thuc");
            entity.Property(e => e.SoBuoiDaTap).HasColumnName("so_buoi_da_tap");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.IdGoiTapNavigation).WithMany(p => p.HoiVienGoiTaps)
                .HasForeignKey(d => d.IdGoiTap)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_hvgt_goitap");

            entity.HasOne(d => d.IdHoiVienNavigation).WithMany(p => p.HoiVienGoiTaps)
                .HasForeignKey(d => d.IdHoiVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_hvgt_hoivien");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.IdNguoiDung).HasName("PK__nguoi_du__75D6A11E4828EC17");

            entity.ToTable("nguoi_dung");

            entity.HasIndex(e => e.TenDangNhap, "UQ__nguoi_du__363698B3C7EE117E").IsUnique();

            entity.Property(e => e.IdNguoiDung).HasColumnName("id_nguoi_dung");
            entity.Property(e => e.GoogleId)
                .HasMaxLength(255)
                .HasColumnName("google_id");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .HasColumnName("mat_khau");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NhaCungCap)
                .HasMaxLength(50)
                .HasDefaultValue("LOCAL")
                .HasColumnName("nha_cung_cap");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(50)
                .HasColumnName("ten_dang_nhap");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("HOAT_DONG")
                .HasColumnName("trang_thai");
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .HasColumnName("vai_tro");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.IdNhanVien).HasName("PK__nhan_vie__2BE0210042D4B2F5");

            entity.ToTable("nhan_vien");

            entity.HasIndex(e => e.IdNguoiDung, "uq_nv_nguoidung").IsUnique();

            entity.Property(e => e.IdNhanVien).HasColumnName("id_nhan_vien");
            entity.Property(e => e.ChucVu)
                .HasMaxLength(50)
                .HasColumnName("chuc_vu");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(3)
                .HasColumnName("gioi_tinh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.IdNguoiDung).HasColumnName("id_nguoi_dung");
            entity.Property(e => e.NgaySinh)
                .HasColumnType("datetime")
                .HasColumnName("ngay_sinh");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .HasColumnName("so_dien_thoai");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("DANG_LAM")
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithOne(p => p.NhanVien)
                .HasForeignKey<NhanVien>(d => d.IdNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_nv_nguoidung");
        });

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasKey(e => e.IdThanhToan).HasName("PK__thanh_to__339F533DA99B4244");

            entity.ToTable("thanh_toan");

            entity.Property(e => e.IdThanhToan).HasColumnName("id_thanh_toan");
            entity.Property(e => e.IdGoiTap).HasColumnName("id_goi_tap");
        
            entity.Property(e => e.TrangThai)
                .HasMaxLength(100)
                .HasColumnName("trang_thai");
            entity.Property(e => e.GhiChu).HasColumnName("ghi_chu");
            entity.Property(e => e.IdHoiVien).HasColumnName("id_hoi_vien");
            entity.Property(e => e.NgayThanhToan)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_thanh_toan");
            entity.Property(e => e.PhuongThuc)
                .HasMaxLength(50)
                .HasColumnName("phuong_thuc");
            entity.Property(e => e.SoTien)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("so_tien");

            entity.Property(e => e.NgayTao)
                .HasColumnName("ngay_tao")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(d => d.IdHoiVienNavigation).WithMany(p => p.ThanhToans)
                .HasForeignKey(d => d.IdHoiVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tt_hoivien");

            entity.HasOne(d => d.IdGoiTapNavigation).WithMany(p => p.ThanhToans)
                .HasForeignKey(d => d.IdGoiTap)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_THANHTOAN_GOITAP");

        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
